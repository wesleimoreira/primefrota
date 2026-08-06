using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class AbastecimentoConfiguration : IEntityTypeConfiguration<Abastecimento> {
        public void Configure(EntityTypeBuilder<Abastecimento> builder) {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Data).IsRequired();
            builder.Property(a => a.Litros).HasPrecision(18, 2);
            builder.Property(a => a.ValorTotal).HasPrecision(18, 2);
            builder.Property(a => a.QuilometragemAtual).IsRequired();
            builder.Property(a => a.TipoCombustivel).IsRequired();

            builder.HasOne(a => a.Veiculo)
                .WithMany(v => v.Abastecimentos)
                .HasForeignKey(a => a.VeiculoId);

            builder.HasOne(a => a.Motorista)
                .WithMany()
                .HasForeignKey(a => a.MotoristaId);
        }
    }
}
