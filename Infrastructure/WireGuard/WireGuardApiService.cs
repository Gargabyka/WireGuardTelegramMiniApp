using System.Text;
using System.Text.Json;
using Application.Contracts;
using Domain.Models;
using Infrastructure.WireGuard.Models.Options;
using Infrastructure.WireGuard.Models.Request;
using Microsoft.Extensions.Options;

namespace Infrastructure.WireGuard;

/// <summary>
/// Сервис для работы с Api WireGuard
/// </summary>
public class WireGuardApiService : WireGuardApiBaseService, IWireGuardApiService
{
    private readonly JsonSerializerOptions _jsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public WireGuardApiService(HttpClient httpClient, IOptions<WireGuardApiOptions> options)
        : base(httpClient, options)
    {
    }

    /// <summary>
    /// Получить клиентов WireGuard
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Возвращает клиентов</returns>
    public async Task<WireGuardClient[]?> GetWireGuardClientsAsync(CancellationToken cancellationToken)
    {
        using var responseMessage = await SendWithAuthRetryAsync(
            () => new HttpRequestMessage(HttpMethod.Get, "/api/wireguard/client"),
            cancellationToken);

        var response = await responseMessage.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<WireGuardClient[]>(response, _jsonSerializerOptions);
    }

    /// <summary>
    /// Скачать конфигурацию WireGuard клиента
    /// </summary>
    /// <param name="clientId">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Массив байтов конфигурации</returns>
    public async Task<byte[]> DownloadConfigAsync(Guid clientId, CancellationToken cancellationToken)
    {
        using var responseMessage = await SendWithAuthRetryAsync(
            () => new HttpRequestMessage(HttpMethod.Get, $"/api/wireguard/client/{clientId}/configuration"),
            cancellationToken);

        return await responseMessage.Content.ReadAsByteArrayAsync(cancellationToken);
    }

    /// <summary>
    /// Удалить клиента WireGuard
    /// </summary>
    /// <param name="clientId">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public async Task DeleteClientAsync(Guid clientId, CancellationToken cancellationToken)
    {
        using var responseMessage = await SendWithAuthRetryAsync(
            () => new HttpRequestMessage(HttpMethod.Delete, $"/api/wireguard/client/{clientId}"),
            cancellationToken);
    }

    /// <summary>
    /// Добавить клиента WireGuard
    /// </summary>
    /// <param name="name">Имя клиента</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public async Task<WireGuardClient> AddClientAsync(string name, CancellationToken cancellationToken)
    {
        var authRequest = new AddClientRequest
        {
            Name = name,
        };

        using var responseMessage = await SendWithAuthRetryAsync(
            () => new HttpRequestMessage(HttpMethod.Post, "/api/wireguard/client")
            {
                Content = new StringContent(JsonSerializer.Serialize(authRequest), Encoding.UTF8, "application/json"),
            },
            cancellationToken);

        var response = await responseMessage.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<WireGuardClient>(response, _jsonSerializerOptions)!;
    }

    /// <summary>
    /// Включить соединение с клиентом
    /// </summary>
    /// <param name="clientId">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public async Task EnableClientAsync(Guid clientId, CancellationToken cancellationToken)
    {
	    using var responseMessage = await SendWithAuthRetryAsync(
		    () => new HttpRequestMessage(HttpMethod.Post, $"/api/wireguard/client/{clientId}/enable"),
		    cancellationToken);
    }

    /// <summary>
    /// Отключить соединение с клиентом
    /// </summary>
    /// <param name="clientId">Идентификатор клиента</param>
    /// <param name="cancellationToken">Токен отмены</param>
    public async Task DisableClientAsync(Guid clientId, CancellationToken cancellationToken)
    {
	    using var responseMessage = await SendWithAuthRetryAsync(
		    () => new HttpRequestMessage(HttpMethod.Post, $"/api/wireguard/client/{clientId}/disable"),
		    cancellationToken);
    }
}