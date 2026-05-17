using Domain.Interfaces;

namespace Domain.Entities;

/// <summary>
/// Дневная статистика трафика клиента WireGuard.
/// </summary>
public class WireGuardPeerDailyTraffic : IEntity
{
	/// <summary>
	/// Идентификатор
	/// </summary>
	public int Id { get; init; }

	/// <summary>
	/// Клиент WireGuard.
	/// </summary>
	public int WireGuardPeerId { get; set; }

	/// <summary>
	/// День статистики.
	/// </summary>
	public DateOnly Date { get; set; }

	/// <summary>
	/// Скачано клиентом, байт
	/// </summary>
	public long ReceivedBytes { get; set; }

	/// <summary>
	/// Отправлено клиентом, байт
	/// </summary>
	public long TransmittedBytes { get; set; }

	/// <summary>
	/// Дата обновления статистики по UTC
	/// </summary>
	public DateTime UpdatedAtUtc { get; set; }

	public virtual WireGuardPeer WireGuardPeer { get; set; }
}