using Application.Queries.GetUserByTelegramId;
using Microsoft.AspNetCore.Mvc;

namespace WireGuardTelegramBotMiniApp.Controllers.Users;

public class UserController : BaseController
{
	[HttpPost]
	public Task<GetUserByTelegramId.Response> GetUserAsync([FromBody] GetUserByTelegramId.Query query, CancellationToken cancellationToken)
		=> Mediator.Send(query, cancellationToken);
}