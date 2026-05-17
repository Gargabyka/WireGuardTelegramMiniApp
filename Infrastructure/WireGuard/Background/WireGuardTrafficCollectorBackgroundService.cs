using Domain.Entities;
using EFCore;
using Infrastructure.WireGuard.Helper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.WireGuard.Background;

/// <summary>
/// Background service для сбора статистики трафика WireGuard
/// </summary>
public sealed class WireGuardTrafficCollectorBackgroundService : BackgroundService
{
	private static readonly TimeSpan _collectInterval = TimeSpan.FromMinutes(1);
	private static readonly TimeSpan _flushInterval = TimeSpan.FromMinutes(15);

	private readonly IServiceScopeFactory _scopeFactory;
	private readonly ILogger<WireGuardTrafficCollectorBackgroundService> _logger;

	private DateTime _lastFlushUtc = DateTime.MinValue;
	private DateOnly? _lastCleanupDate;

	public WireGuardTrafficCollectorBackgroundService(
		IServiceScopeFactory scopeFactory,
		ILogger<WireGuardTrafficCollectorBackgroundService> logger)
	{
		_scopeFactory = scopeFactory;
		_logger = logger;
	}

	/// <summary>
	/// Получение и запись статистики трафика WireGuard
	/// </summary>
	/// <remarks>
	/// Каждую минуту трафик получаем и сохраняем в Redis.
	/// Каждые 15 минут трафик записываем в базу данных.
	/// Проверяем, если есть записи больше 2 месяцев, и удаляем их
	/// </remarks>
	/// <param name="stoppingToken">Токен отмены</param>
	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		while (!stoppingToken.IsCancellationRequested)
		{
			try
			{
				await CollectAsync(stoppingToken);

				if (DateTime.UtcNow - _lastFlushUtc >= _flushInterval)
				{
					await FlushToDatabaseAsync(stoppingToken);
					_lastFlushUtc = DateTime.UtcNow;
				}
			}
			catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
			{
				break;
			}
			catch (Exception exception)
			{
				_logger.LogError(exception, "WireGuard traffic collection failed");
			}

			await Task.Delay(_collectInterval, stoppingToken);
		}
	}

	/// <summary>
	/// Сбор статистики
	/// </summary>
	/// <param name="cancellationToken">Токен отмены</param>
	private async Task CollectAsync(CancellationToken cancellationToken)
	{
		using var scope = _scopeFactory.CreateScope();

		var commandService = scope.ServiceProvider.GetRequiredService<WireGuardDumpCommandService>();
		var redisService = scope.ServiceProvider.GetRequiredService<WireGuardTrafficRedisService>();

		var dump = await commandService.GetDumpAsync(cancellationToken);
		var peersTraffic = WireGuardDumpParser.Parse(dump);

		foreach (var peerTraffic in peersTraffic)
		{
			await redisService.UpdateLastAndGetDeltaAsync(
				peerTraffic.PublicKey,
				peerTraffic.ReceivedBytes,
				peerTraffic.TransmittedBytes);
		}
	}

	/// <summary>
	/// Запись трафика в бд
	/// </summary>
	/// <param name="cancellationToken">Токен отмены</param>
	private async Task FlushToDatabaseAsync(CancellationToken cancellationToken)
	{
		using var scope = _scopeFactory.CreateScope();

		var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
		var redisService = scope.ServiceProvider.GetRequiredService<WireGuardTrafficRedisService>();

		var peers = await dbContext.WireGuardPeers
			.ToArrayAsync(cancellationToken);

		var peersByPublicKey = peers
			.GroupBy(x => x.PublicKey)
			.ToDictionary(x => x.Key, x => x.First());

		var pendingTraffic = await redisService.GetPendingTrafficAndResetAsync(peersByPublicKey.Keys.ToArray());

		await DeleteOldTrafficIfNeededAsync(dbContext, cancellationToken);

		if (pendingTraffic.Count == 0)
		{
			return;
		}

		var today = DateOnly.FromDateTime(DateTime.UtcNow);

		var existingDailyTraffic = await dbContext.WireGuardPeerDailyTraffics
			.Where(x => x.Date == today)
			.ToArrayAsync(cancellationToken);

		var existingByPeerId = existingDailyTraffic.ToDictionary(x => x.WireGuardPeerId);

		foreach (var item in pendingTraffic)
		{
			if (!peersByPublicKey.TryGetValue(item.Key, out var peer))
			{
				continue;
			}

			if (!existingByPeerId.TryGetValue(peer.Id, out var dailyTraffic))
			{
				dailyTraffic = new WireGuardPeerDailyTraffic
				{
					WireGuardPeerId = peer.Id,
					Date = today,
					ReceivedBytes = 0,
					TransmittedBytes = 0,
					UpdatedAtUtc = DateTime.UtcNow,
				};

				dbContext.WireGuardPeerDailyTraffics.Add(dailyTraffic);
				existingByPeerId[peer.Id] = dailyTraffic;
			}

			dailyTraffic.ReceivedBytes += item.Value.ReceivedBytes;
			dailyTraffic.TransmittedBytes += item.Value.TransmittedBytes;
			dailyTraffic.UpdatedAtUtc = DateTime.UtcNow;
		}

		await DeleteOldTrafficAsync(dbContext, cancellationToken);

		await dbContext.SaveChangesAsync(cancellationToken);
	}

	/// <summary>
	/// Проверяет необходимость удаления старой статистики
	/// </summary>
	/// <param name="dbContext">Контекст бд</param>
	/// <param name="cancellationToken">Токен отмены</param>
	private async Task DeleteOldTrafficIfNeededAsync(
		AppDbContext dbContext,
		CancellationToken cancellationToken)
	{
		var today = DateOnly.FromDateTime(DateTime.UtcNow);

		if (_lastCleanupDate == today)
		{
			return;
		}

		await DeleteOldTrafficAsync(dbContext, cancellationToken);

		_lastCleanupDate = today;
	}

	/// <summary>
	/// Удалить старые данные о трафике
	/// </summary>
	/// <param name="dbContext">Контекст базы данных</param>
	/// <param name="cancellationToken">Токен отмены</param>
	private async Task DeleteOldTrafficAsync(AppDbContext dbContext, CancellationToken cancellationToken)
	{
		var minDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(-2));

		await dbContext.WireGuardPeerDailyTraffics
			.Where(x => x.Date < minDate)
			.ExecuteDeleteAsync(cancellationToken);
	}
}