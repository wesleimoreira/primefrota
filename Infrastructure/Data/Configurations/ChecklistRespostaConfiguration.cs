using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class ChecklistRespostaConfiguration : IEntityTypeConfiguration<ChecklistResposta> {
        public void Configure(EntityTypeBuilder<ChecklistResposta> builder) {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Descricao).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Conforme).IsRequired();
            builder.Property(r => r.Observacao).HasMaxLength(300);
        }
    }
}
