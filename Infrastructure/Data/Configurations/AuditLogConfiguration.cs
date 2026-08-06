using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog> {
        public void Configure(EntityTypeBuilder<AuditLog> builder) {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Entidade).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Acao).IsRequired().HasMaxLength(20);
            builder.Property(a => a.UserEmail).HasMaxLength(256);
            builder.Property(a => a.UserId).HasMaxLength(450); // mesmo tamanho do IdentityUser.Id
            builder.Property(a => a.Detalhes).HasColumnType("text");

            // Índice para consultas por empresa + período (tela de auditoria)
            builder.HasIndex(a => new { a.EmpresaId, a.Timestamp });

            // Índice para buscar histórico de uma entidade específica
            builder.HasIndex(a => new { a.Entidade, a.EntidadeId });
        }
    }
}
