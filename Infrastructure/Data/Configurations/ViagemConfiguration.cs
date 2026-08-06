using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class ViagemConfiguration : IEntityTypeConfiguration<Viagem> {
        public void Configure(EntityTypeBuilder<Viagem> builder) {
            builder.HasKey(v => v.Id);

            builder.Property(v => v.Origem).IsRequired().HasMaxLength(200);
            builder.Property(v => v.Destino).IsRequired().HasMaxLength(200);
            builder.Property(v => v.Observacoes).HasMaxLength(500);
            builder.Property(v => v.DataSaida).IsRequired();
            builder.Property(v => v.KmSaida).IsRequired();
            builder.Property(v => v.Status).IsRequired();

            builder.Ignore(v => v.DistanciaPercorrida);

            builder.HasOne(v => v.Veiculo)
                .WithMany(ve => ve.Viagens)
                .HasForeignKey(v => v.VeiculoId);

            builder.HasOne(v => v.Motorista)
                .WithMany()
                .HasForeignKey(v => v.MotoristaId);
        }
    }
}
