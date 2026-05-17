using Infrastructure.WireGuard.Models;

namespace Infrastructure.WireGuard.Helper;

/// <summary>
/// Класс для парсинга вывода команды wg show dump
/// </summary>
public static class WireGuardDumpParser
{
	public static IReadOnlyCollection<WireGuardDumpPeerTraffic> Parse(string dump)
	{
		var result = new List<WireGuardDumpPeerTraffic>();

		var lines = dump.Split(
			['\r', '\n'],
			StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		foreach (var line in lines)
		{
			var columns = line.Split('\t');

			// Первая строка interface:
			// private_key public_key listen_port fwmark
			if (columns.Length < 8)
			{
				continue;
			}

			var publicKey = columns[0];

			if (!long.TryParse(columns[5], out var receivedBytes))
			{
				continue;
			}

			if (!long.TryParse(columns[6], out var transmittedBytes))
			{
				continue;
			}

			result.Add(new WireGuardDumpPeerTraffic
			{
				PublicKey = publicKey,
				ReceivedBytes = receivedBytes,
				TransmittedBytes = transmittedBytes,
			});
		}

		return result;
	}
}