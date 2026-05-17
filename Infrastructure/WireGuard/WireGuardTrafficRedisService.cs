using StackExchange.Redis;

namespace Infrastructure.WireGuard;

/// <summary>
/// Сервис для работы с Redis для хранения и обновления статистики трафика WireGuard
/// </summary>
public sealed class WireGuardTrafficRedisService
{
	private const string LastReceivedSuffix = "last:rx";
	private const string LastTransmittedSuffix = "last:tx";
	private const string PendingReceivedSuffix = "pending:rx";
	private const string PendingTransmittedSuffix = "pending:tx";

	private readonly IDatabase _database;

	public WireGuardTrafficRedisService(IConnectionMultiplexer connectionMultiplexer)
	{
		_database = connectionMultiplexer.GetDatabase();
	}

	/// <summary>
	/// Обновление статистики трафика WireGuard для указанного публичного ключа
	/// </summary>
	/// <param name="publicKey">Публичный ключ</param>
	/// <param name="currentReceivedBytes">Текущее количество принятых байт</param>
	/// <param name="currentTransmittedBytes">Текущее количество переданных байт</param>
	/// <returns>Дельта статистики трафика WireGuard</returns>
	public async Task<(long ReceivedDelta, long TransmittedDelta)> UpdateLastAndGetDeltaAsync(
		string publicKey,
		long currentReceivedBytes,
		long currentTransmittedBytes)
	{
		var lastReceivedKey = GetKey(publicKey, LastReceivedSuffix);
		var lastTransmittedKey = GetKey(publicKey, LastTransmittedSuffix);

		var lastReceivedValue = await _database.StringGetAsync(lastReceivedKey);
		var lastTransmittedValue = await _database.StringGetAsync(lastTransmittedKey);

		await _database.StringSetAsync(lastReceivedKey, currentReceivedBytes);
		await _database.StringSetAsync(lastTransmittedKey, currentTransmittedBytes);

		if (!lastReceivedValue.HasValue || !lastTransmittedValue.HasValue)
		{
			return (0, 0);
		}

		var lastReceivedBytes = (long)lastReceivedValue;
		var lastTransmittedBytes = (long)lastTransmittedValue;

		var receivedDelta = currentReceivedBytes >= lastReceivedBytes
			? currentReceivedBytes - lastReceivedBytes
			: currentReceivedBytes;

		var transmittedDelta = currentTransmittedBytes >= lastTransmittedBytes
			? currentTransmittedBytes - lastTransmittedBytes
			: currentTransmittedBytes;

		if (receivedDelta > 0)
		{
			await _database.StringIncrementAsync(GetKey(publicKey, PendingReceivedSuffix), receivedDelta);
		}

		if (transmittedDelta > 0)
		{
			await _database.StringIncrementAsync(GetKey(publicKey, PendingTransmittedSuffix), transmittedDelta);
		}

		return (receivedDelta, transmittedDelta);
	}

	/// <summary>
	/// Получить статистику трафика WireGuard, которая накопилась в Redis
	/// </summary>
	/// <param name="publicKeys">Публичный ключ</param>
	/// <returns>Возвращает публичный ключ и статистику трафика</returns>
	public async Task<IReadOnlyDictionary<string, PendingTraffic>> GetPendingTrafficAndResetAsync(
		IReadOnlyCollection<string> publicKeys)
	{
		var result = new Dictionary<string, PendingTraffic>();

		foreach (var publicKey in publicKeys)
		{
			var receivedBytes = await GetAndResetAsync(GetKey(publicKey, PendingReceivedSuffix));
			var transmittedBytes = await GetAndResetAsync(GetKey(publicKey, PendingTransmittedSuffix));

			if (receivedBytes == 0 && transmittedBytes == 0)
			{
				continue;
			}

			result[publicKey] = new PendingTraffic(receivedBytes, transmittedBytes);
		}

		return result;
	}

	private async Task<long> GetAndResetAsync(string key)
	{
		const string Script = """
		                      local value = redis.call('GET', KEYS[1])
		                      redis.call('SET', KEYS[1], 0)
		                      return value or 0
		                      """;

		var value = await _database.ScriptEvaluateAsync(
			Script,
			[(RedisKey)key]);

		return (long)value;
	}

	private string GetKey(string publicKey, string suffix)
		=> $"wg:traffic:{publicKey}:{suffix}";

	public readonly record struct PendingTraffic(long ReceivedBytes, long TransmittedBytes);
}