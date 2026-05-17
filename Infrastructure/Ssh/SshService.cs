using Infrastructure.Ssh.Models;
using Microsoft.Extensions.Options;
using Renci.SshNet;

namespace Infrastructure.Ssh;

/// <summary>
/// Сервис для работы с SSH
/// </summary>
public class SshService
{
	private readonly SshOptions _sshOptions;

	public SshService(IOptions<SshOptions> sshOptions)
	{
		_sshOptions = sshOptions.Value;
	}

	/// <summary>
	/// Запускает SSH команду на удалённом хосте
	/// </summary>
	/// <param name="command">Команда</param>
	/// <param name="cancellationToken">Токен отмены</param>
	public async Task<Stream> RunSshCommandAsync(string command, CancellationToken cancellationToken)
	{
		// SSH.NET не поддерживает CancellationToken “нативно”, делаем best-effort.
		await using (cancellationToken.Register(() =>
		             {
			             // best-effort: в реальности команду на удалённой стороне это может не остановить
		             }))
		{
			using var sshClient = CreateSshClient();
			await sshClient.ConnectAsync(cancellationToken);

			var cmd = sshClient.CreateCommand(command);
			cmd.Execute();
			var exit = cmd.ExitStatus;
			var err = cmd.Error;

			sshClient.Disconnect();

			if (exit != 0)
			{
				throw new InvalidOperationException($"SSH команда завершилась с ошибкой (exit={exit}). Error: {err}");
			}

			return cmd.OutputStream;
		}
	}

	private SshClient CreateSshClient()
	{
		var authenticationMethod = new PasswordAuthenticationMethod(_sshOptions.Username, _sshOptions.Password);
		var connectionInfo = new ConnectionInfo(
			_sshOptions.Host,
			_sshOptions.Port,
			_sshOptions.Username,
			authenticationMethod);
		return new SshClient(connectionInfo);
	}
}