using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class EmpresaConfiguration : IEntityTypeConfiguration<Empresa> {
        public void Configure(EntityTypeBuilder<Empresa> builder) {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Nome).IsRequired().HasMaxLength(200);
            builder.Property(e => e.NomeFantasia).IsRequired().HasMaxLength(200);
            builder.Property(e => e.CNPJ).IsRequired().HasMaxLength(14);
            builder.Property(e => e.Email).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Telefone).HasMaxLength(20);
            builder.Property(e => e.LogoUrl).HasMaxLength(500);
            builder.Property(e => e.CorPrimaria).IsRequired().HasMaxLength(7);
            builder.Property(e => e.Plano).IsRequired();
            builder.Property(e => e.Status).IsRequired();
            builder.Property(e => e.DataVencimentoPlano).IsRequired();

            builder.HasIndex(e => e.CNPJ).IsUnique();
            builder.HasIndex(e => e.Email).IsUnique();

            builder.HasMany(e => e.Pagamentos)
                .WithOne(p => p.Empresa)
                .HasForeignKey(p => p.EmpresaId);
        }
    }
}
