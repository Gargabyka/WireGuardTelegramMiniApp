using Application.Contracts;
using Application.Contracts.Repository;
using Domain.Interfaces;
using MediatR;

namespace Application.Command.WireGuard.DeleteWireGuardClient;

public partial class DeleteWireGuardClient
{
	internal class Handler : IRequestHandler<Command>
	{
		private readonly IWireGuardPeerRepository _wireGuardPeerRepository;
		private readonly IWireGuardApiService _wireGuardApiService;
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
			var wireGuardPeer = await _wireGuardPeerRepository.GetByWireGuardIdAsync(request.ClientId, cancellationToken);
			if (wireGuardPeer is null)
			{
				throw new ArgumentException($"Не удалось найти клиента по конкретному Id: {request.ClientId}");
			}

			await _wireGuardApiService.DeleteClientAsync(wireGuardPeer.WireGuardId, cancellationToken);
			_wireGuardPeerRepository.Remove(wireGuardPeer);

			await _unitOfWork.SaveChangesAsync(cancellationToken);
		}
	}
}