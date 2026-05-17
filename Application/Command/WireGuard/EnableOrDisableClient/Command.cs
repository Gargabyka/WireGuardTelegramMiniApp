using MediatR;

namespace Application.Command.WireGuard.EnableOrDisableClient;

/// <summary>
/// Команда на влючение или отключение клиента
/// </summary>
public partial class EnableOrDisableClient
{
	public record Command(Guid ClientId) : IRequest;
}