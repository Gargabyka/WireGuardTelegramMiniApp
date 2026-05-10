using MediatR;

namespace Application.Queries.GetUserByTelegramId;

public partial class GetUserByTelegramId
{
	public record Query(long TelegramId) : IRequest<Response>;
}