namespace Infrastructure.WireGuard.Models.Options;

/// <summary>
/// Настройки WireGuard Api
/// </summary>
public class WireGuardApiOptions
{
	/// <summary>
	/// Url до API
	/// </summary>
	public required string ApiUrl { get; init; }

	/// <summary>
	/// Пароль от API
	/// </summary>
	public required string ApiPassword { get; init; }
}