namespace Infrastructure.Options;

/// <summary>
/// Настройки для телеграм бота
/// </summary>
public class TelegramOptions
{
	/// <summary>
	/// Токен бота
	/// </summary>
	public required string Token { get; init; }

	/// <summary>
	/// Идентификаторы админов
	/// </summary>
	public required long[] AdminIds { get; init; }
}