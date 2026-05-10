using JetBrains.Annotations;
using MediatR;

namespace Application.Queries.GetUserByTelegramId;

public partial class GetUserByTelegramId
{
	[UsedImplicitly]
	internal class Handler : IRequestHandler<Query, Response>
	{
		public Task<Response> Handle(Query request, CancellationToken cancellationToken)
		{
			throw new NotImplementedException();
		}
	}
}