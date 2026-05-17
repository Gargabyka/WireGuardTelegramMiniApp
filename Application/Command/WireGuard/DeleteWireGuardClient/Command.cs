using MediatR;

namespace Application.Command.WireGuard.DeleteWireGuardClient;

/// <summary>
/// Удалить клиента WireGuard
/// </summary>
public partial class DeleteWireGuardClient
{
	/// <summary>
	/// Удаление клиента WireGuard
	/// </summary>
	/// <param name="ClientId">Идентификатор клиента WireGuard</param>
	public record Command(Guid ClientId) : IRequest;
}