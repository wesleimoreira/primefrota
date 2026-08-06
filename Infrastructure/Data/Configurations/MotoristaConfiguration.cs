using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class MotoristaConfiguration : IEntityTypeConfiguration<Motorista> {
        public void Configure(EntityTypeBuilder<Motorista> builder) {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Nome).IsRequired().HasMaxLength(200);
            builder.Property(m => m.CNH).IsRequired().HasMaxLength(11);

            builder.Property(m => m.Telefone)
                .HasConversion(
                    t => (string)t,
                    s => (Telefone)s)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(m => m.Email)
                .HasConversion(
                    e => (string)e,
                    s => (Email)s)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.ValidadeCNH).IsRequired();
            builder.Property(m => m.Status).IsRequired();
            builder.Property(m => m.CategoriaCNH).IsRequired();
            builder.Property(m => m.PontosAcumulados).IsRequired().HasDefaultValue(0);

            builder.HasIndex(m => new { m.EmpresaId, m.CNH }).IsUnique();
            builder.HasIndex(m => new { m.EmpresaId, m.Email }).IsUnique();
        }
    }
}
