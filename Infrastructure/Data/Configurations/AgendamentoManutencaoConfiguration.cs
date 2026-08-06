using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class AgendamentoManutencaoConfiguration : IEntityTypeConfiguration<AgendamentoManutencao> {
        public void Configure(EntityTypeBuilder<AgendamentoManutencao> builder) {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Descricao).IsRequired().HasMaxLength(300);
            builder.Property(a => a.TipoManutencao).IsRequired();
            builder.Property(a => a.Ativo).IsRequired();

            builder.Ignore(a => a.ProximaExecucaoKm);
            builder.Ignore(a => a.ProximaExecucaoData);

            builder.HasOne(a => a.Veiculo)
                .WithMany(v => v.Agendamentos)
                .HasForeignKey(a => a.VeiculoId);
        }
    }
}
