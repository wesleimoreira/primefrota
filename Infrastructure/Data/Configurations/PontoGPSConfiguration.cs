using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class PontoGPSConfiguration : IEntityTypeConfiguration<PontoGPS> {
        public void Configure(EntityTypeBuilder<PontoGPS> builder) {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Latitude).IsRequired();
            builder.Property(p => p.Longitude).IsRequired();
            builder.Property(p => p.Timestamp).IsRequired();

            builder.HasOne(p => p.Viagem)
                .WithMany()
                .HasForeignKey(p => p.ViagemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Veiculo)
                .WithMany()
                .HasForeignKey(p => p.VeiculoId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(p => p.ViagemId);
            builder.HasIndex(p => p.VeiculoId);
            builder.HasIndex(p => p.Timestamp);
        }
    }
}
