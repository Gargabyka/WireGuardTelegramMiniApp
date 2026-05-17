namespace Infrastructure.Helper;

public static class SshHelper
{
	/// <summary>
	/// Экранирует запрос для SSH
	/// </summary>
	/// <param name="value">Значение</param>
	/// <returns>Возвращает экранированное значение для SSH</returns>
	public static string EscapeSh(string value)
		=> "'" + value.Replace("'", "'\"'\"'") + "'";
}