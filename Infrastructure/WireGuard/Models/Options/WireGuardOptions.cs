namespace Infrastructure.WireGuard.Models.Options;

/// <summary>
/// Настройки WireGuard
/// </summary>
public class WireGuardOptions
{
	/// <summary>
	/// Имя интерфейса WireGuard (обычно wg0)
	/// </summary>
	public required string InterfaceName { get; init; }

	/// <summary>
	/// Имя контейнера WireGuard (wg-easy)
	/// </summary>
	public required string ContainerName { get; init; }
}