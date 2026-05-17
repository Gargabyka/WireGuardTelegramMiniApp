namespace Infrastructure.WireGuard.Models;

/// <summary>
/// Дамп трафика пира WireGuard
/// </summary>
public class WireGuardDumpPeerTraffic
{
	/// <summary>
	/// Публичный ключ пира
	/// </summary>
	public required string PublicKey { get; init; }

	/// <summary>
	/// Скачано клиентом, байт.
	/// </summary>
	public long ReceivedBytes { get; init; }

	/// <summary>
	/// Отправлено клиентом, байт
	/// </summary>
	public long TransmittedBytes { get; init; }
}