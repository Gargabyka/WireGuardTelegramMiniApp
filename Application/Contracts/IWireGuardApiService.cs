using Domain.Models;

namespace Application.Contracts;

public interface IWireGuardApiService
{
	Task<WireGuardClient[]?> GetWireGuardClientsAsync(CancellationToken cancellationToken);

	Task<byte[]> DownloadConfigAsync(Guid clientId, CancellationToken cancellationToken);

	Task DeleteClientAsync(Guid clientId, CancellationToken cancellationToken);

	Task<WireGuardClient> AddClientAsync(string name, CancellationToken cancellationToken);

	Task EnableClientAsync(Guid clientId, CancellationToken cancellationToken);

	Task DisableClientAsync(Guid clientId, CancellationToken cancellationToken);
}