using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class ManutencaoConfiguration : IEntityTypeConfiguration<Manutencao> {
        public void Configure(EntityTypeBuilder<Manutencao> builder) {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Descricao).IsRequired().HasMaxLength(500);
            builder.Property(m => m.DataEntrada).IsRequired();
            builder.Property(m => m.CustoEstimado).HasPrecision(18, 2);
            builder.Property(m => m.CustoFinal).HasPrecision(18, 2);
            builder.Property(m => m.Tipo).IsRequired();

            builder.Ignore(m => m.Finalizada);

            builder.HasOne(m => m.Veiculo)
                .WithMany(v => v.Manutencoes)
                .HasForeignKey(m => m.VeiculoId);
        }
    }
}
