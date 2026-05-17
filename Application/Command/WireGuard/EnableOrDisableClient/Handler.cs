using Application.Contracts;
using Application.Contracts.Repository;
using Domain.Interfaces;
using MediatR;

namespace Application.Command.WireGuard.EnableOrDisableClient;

public partial class EnableOrDisableClient
{
	internal class Handler : IRequestHandler<Command>
	{
		private readonly IWireGuardApiService _wireGuardApiService;
		private readonly IWireGuardPeerRepository _wireGuardPeerRepository;
		private readonly IUnitOfWork _unitOfWork;

		public Handler(
			IWireGuardPeerRepository wireGuardPeerRepository,
			IWireGuardApiService wireGuardApiService,
			IUnitOfWork unitOfWork)
		{
			_wireGuardPeerRepository = wireGuardPeerRepository;
			_wireGuardApiService = wireGuardApiService;
			_unitOfWork = unitOfWork;
		}

		public async Task Handle(Command request, CancellationToken cancellationToken)
		{
			var peer = await _wireGuardPeerRepository.GetByWireGuardIdAsync(request.ClientId, cancellationToken);
			if (peer is null)
			{
				throw new ArgumentException($"Не удалось найти клиента по конкретному Id: {request.ClientId}");
			}

			if(peer.IsEnabled)
			{
				await _wireGuardApiService.DisableClientAsync(peer.WireGuardId, cancellationToken);
			}
			else
			{
				await _wireGuardApiService.EnableClientAsync(peer.WireGuardId, cancellationToken);
			}

			peer.IsEnabled = !peer.IsEnabled;
			await _unitOfWork.SaveChangesAsync(cancellationToken);
		}
	}
}