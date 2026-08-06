using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class PneuConfiguration : IEntityTypeConfiguration<Pneu> {
        public void Configure(EntityTypeBuilder<Pneu> builder) {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Marca).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Modelo).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Posicao).HasMaxLength(50);
            builder.Property(p => p.VidaUtilKm).IsRequired();
            builder.Property(p => p.Status).IsRequired();

            builder.HasOne(p => p.Veiculo)
                .WithMany(v => v.Pneus)
                .HasForeignKey(p => p.VeiculoId)
                .IsRequired(false);
        }
    }
}
