namespace Infrastructure.Ssh.Models;

/// <summary>
/// Настройки SSH
/// </summary>
public class SshOptions
{
	/// <summary>
	/// Включить применение через SSH.
	/// </summary>
	public bool Enabled { get; init; }

	/// <summary>
	/// Url SSH
	/// </summary>
	public required string Host { get; init; }

	/// <summary>
	/// Порт SSH
	/// </summary>
	public int Port { get; init; }

	/// <summary>
	/// Пользователь SSH
	/// </summary>
	public required string Username { get; init; }

	/// <summary>
	/// Пароль SSH
	/// </summary>
	public required string Password { get; init; }
}