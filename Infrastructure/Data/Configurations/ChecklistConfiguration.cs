using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class ChecklistConfiguration : IEntityTypeConfiguration<Checklist> {
        public void Configure(EntityTypeBuilder<Checklist> builder) {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Tipo).IsRequired();
            builder.Property(c => c.Status).IsRequired();
            builder.Property(c => c.DataInspecao).IsRequired();
            builder.Property(c => c.Observacoes).HasMaxLength(500);

            builder.Ignore(c => c.TodosConformes);
            builder.Ignore(c => c.TotalItens);
            builder.Ignore(c => c.ItensConformes);

            builder.HasOne(c => c.Veiculo)
                .WithMany()
                .HasForeignKey(c => c.VeiculoId);

            builder.HasOne(c => c.Motorista)
                .WithMany()
                .HasForeignKey(c => c.MotoristaId);

            builder.HasOne(c => c.Viagem)
                .WithMany()
                .HasForeignKey(c => c.ViagemId)
                .IsRequired(false);

            builder.HasMany(c => c.Respostas)
                .WithOne(r => r.Checklist)
                .HasForeignKey(r => r.ChecklistId);
        }
    }
}
