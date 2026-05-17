using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace EFCore.Configurations;

public sealed class WireGuardPeerDailyTrafficConfiguration : IEntityTypeConfiguration<WireGuardPeerDailyTraffic>
{
	public void Configure(EntityTypeBuilder<WireGuardPeerDailyTraffic> builder)
	{
		builder.HasKey(x => x.Id);

		builder.Property(x => x.WireGuardPeerId)
			.IsRequired();

		var dateOnlyConverter = new ValueConverter<DateOnly, string>(
			v => v.ToString("yyyy-MM-dd"),
			v => DateOnly.Parse(v));

		builder.Property(x => x.Date)
			.HasConversion(dateOnlyConverter)
			.IsRequired();

		builder.Property(x => x.ReceivedBytes)
			.IsRequired();

		builder.Property(x => x.TransmittedBytes)
			.IsRequired();

		builder.Property(x => x.UpdatedAtUtc)
			.IsRequired();

		builder.HasOne(x => x.WireGuardPeer)
			.WithMany()
			.HasForeignKey(x => x.WireGuardPeerId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasIndex(x => new
			{
				x.WireGuardPeerId,
				x.Date,
			})
			.IsUnique();
	}
}