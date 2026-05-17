using Application.Contracts;
using Application.Contracts.Repository;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Command.WireGuard.AddWireGuardClient;

public partial class AddWireGuardClient
{
	internal class Handler : IRequestHandler<Command>
	{
		private readonly IWireGuardApiService _wireGuardApiService;
		private readonly ITelegramUserRepository _telegramUserRepository;
		private readonly IWireGuardPeerRepository _wireGuardPeerRepository;
		private readonly IWireGuardUserRepository _wireGuardUserRepository;
		private readonly IUnitOfWork _unitOfWork;

		public Handler(
			IWireGuardApiService wireGuardApiService,
			ITelegramUserRepository telegramUserRepository,
			IWireGuardPeerRepository wireGuardPeerRepository,
			IWireGuardUserRepository wireGuardUserRepository,
			IUnitOfWork unitOfWork)
		{
			_wireGuardApiService = wireGuardApiService;
			_telegramUserRepository = telegramUserRepository;
			_wireGuardPeerRepository = wireGuardPeerRepository;
			_wireGuardUserRepository = wireGuardUserRepository;
			_unitOfWork = unitOfWork;
		}

		public async Task Handle(Command request, CancellationToken cancellationToken)
		{
			var telegramUser =
				await _telegramUserRepository.GetUserByTelegramIdAsync(request.TelegramId, cancellationToken);

			if (telegramUser is null)
			{
				throw new InvalidOperationException($"Не удалось найти пользователя с ID {request.TelegramId}");
			}

			var client = await _wireGuardApiService.AddClientAsync(request.Name, cancellationToken);

			var peer = WireGuardPeer.Create(
				client.Id,
				client.Name,
				client.Enabled,
				client.Address,
				client.PublicKey,
				client.CreatedAt);
			_wireGuardPeerRepository.Add(peer);

			var wireGuardUser = WireGuardUser.Create(telegramUser, peer);
			_wireGuardUserRepository.Add(wireGuardUser);

			await _unitOfWork.SaveChangesAsync(cancellationToken);
		}
	}
}