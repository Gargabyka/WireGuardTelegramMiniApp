using System.Net;
using Application.Contracts;
using Infrastructure.Options;
using Infrastructure.Ssh;
using Infrastructure.Ssh.Models;
using Infrastructure.WireGuard;
using Infrastructure.WireGuard.Background;
using Infrastructure.WireGuard.Models.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Infrastructure;

public static class DiContainerExtensions
{
	public static void AddInfrastructureConfiguration(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		services.AddOptions<WireGuardApiOptions>()
			.Bind(configuration.GetSection("WireGuardApi"))
			.ValidateOnStart();

		services.AddOptions<WireGuardOptions>()
			.Bind(configuration.GetSection("WireGuard"))
			.ValidateOnStart();

		services.AddOptions<SshOptions>()
			.Bind(configuration.GetSection("Ssh"))
			.ValidateOnStart();

		services.AddOptions<TelegramOptions>()
			.Bind(configuration.GetSection("Telegram"))
			.ValidateOnStart();

		services.AddSingleton<IConnectionMultiplexer>(_ =>
			ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));

		services.AddScoped<SshService>();
		services.AddScoped<WireGuardDumpCommandService>();
		services.AddScoped<WireGuardTrafficRedisService>();

		services.AddHostedService<WireGuardTrafficCollectorBackgroundService>();


		services.AddHttpClient<IWireGuardApiService, WireGuardApiService>((sp, client) =>
			{
				var options = sp.GetRequiredService<IOptions<WireGuardApiOptions>>().Value;
				client.BaseAddress = new Uri(options.ApiUrl);
			})
			.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
			{
				CookieContainer = new CookieContainer(),
				AutomaticDecompression = DecompressionMethods.All,
			});
	}
}