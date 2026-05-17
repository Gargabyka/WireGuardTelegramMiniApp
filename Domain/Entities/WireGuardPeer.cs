using Domain.Interfaces;

namespace Domain.Entities;

/// <summary>
/// Соединения WireGuard
/// </summary>
public class WireGuardPeer : IEntity
{
	/// <summary>
	/// Идентификатор
	/// </summary>
	public int Id { get; init; }

	/// <summary>
	/// Идентификатор WireGuard
	/// </summary>
	public Guid WireGuardId { get; set; }

	/// <summary>
	/// Имя клиента
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// Признак включения VPN
	/// </summary>
	public bool IsEnabled { get; set; }

	/// <summary>
	/// Адрес
	/// </summary>
	public string Address { get; set; }

	/// <summary>
	/// Публичный ключ
	/// </summary>
	public string PublicKey { get; set; }

	/// <summary>
	/// Дата создания
	/// </summary>
	public DateOnly CreatedAt { get; set; }

	public static WireGuardPeer Create(
		Guid wireGuardId,
		string name,
		bool isEnabled,
		string address,
		string publicKey,
		DateTimeOffset createdAt)
	{
		return new WireGuardPeer
		{
			WireGuardId = wireGuardId,
			Name = name,
			IsEnabled = isEnabled,
			Address = address,
			PublicKey = publicKey,
			CreatedAt = DateOnly.FromDateTime(createdAt.DateTime),
		};
	}
}