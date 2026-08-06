using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class MultaConfiguration : IEntityTypeConfiguration<Multa> {
        public void Configure(EntityTypeBuilder<Multa> builder) {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Descricao).IsRequired().HasMaxLength(500);
            builder.Property(m => m.Local).IsRequired().HasMaxLength(200);
            builder.Property(m => m.Valor).IsRequired().HasPrecision(18, 2);
            builder.Property(m => m.Pontos).IsRequired();
            builder.Property(m => m.Paga).IsRequired();
            builder.Property(m => m.DataOcorrencia).IsRequired();

            builder.HasOne(m => m.Veiculo)
                .WithMany()
                .HasForeignKey(m => m.VeiculoId);

            builder.HasOne(m => m.Motorista)
                .WithMany()
                .HasForeignKey(m => m.MotoristaId);
        }
    }
}
