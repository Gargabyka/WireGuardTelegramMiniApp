using System.Diagnostics;
using System.Text;
using Infrastructure.WireGuard.Models.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.WireGuard;

public sealed class WireGuardDumpCommandService
{
	private readonly ILogger<WireGuardDumpCommandService> _logger;
	private readonly WireGuardOptions _wireGuardOptions;

	public WireGuardDumpCommandService(ILogger<WireGuardDumpCommandService> logger, IOptions<WireGuardOptions> wireGuardOptions)
	{
		_logger = logger;
		_wireGuardOptions = wireGuardOptions.Value;
	}

	public async Task<string> GetDumpAsync(CancellationToken cancellationToken)
	{
		using var process = new Process();

		process.StartInfo = new ProcessStartInfo
		{
			FileName = "docker",
			Arguments = $"exec {_wireGuardOptions.ContainerName} wg show {_wireGuardOptions.InterfaceName} dump",
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			UseShellExecute = false,
			CreateNoWindow = true,
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8,
		};

		process.Start();

		var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
		var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

		await process.WaitForExitAsync(cancellationToken);

		var output = await outputTask;
		var error = await errorTask;

		if (process.ExitCode != 0)
		{
			_logger.LogError(
				"Команда по дампу статистики завершилась с ошибкой {ExitCode}. Ошибка: {Error}",
				process.ExitCode,
				error);

			throw new InvalidOperationException($"Не удалось получить дамп статистики wireguard: {error}");
		}

		return output;
	}
}