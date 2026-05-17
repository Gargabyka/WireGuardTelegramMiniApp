using MediatR;

namespace Application.Command.WireGuard.AddWireGuardClient;

/// <summary>
/// Добавить нового клиента в WireGuard
/// </summary>
public partial class AddWireGuardClient
{
	/// <summary>
	/// Создает нового клиента в WireGuard
	/// </summary>
	/// <param name="TelegramId">Идентификатор Telegram пользователя</param>
	/// <param name="Name">Имя клиента</param>
	public record Command(long TelegramId, string Name) : IRequest;
}