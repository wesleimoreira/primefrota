using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo> {
        public void Configure(EntityTypeBuilder<Veiculo> builder) {
            builder.HasKey(v => v.Id);

            builder.Property(v => v.Marca).IsRequired().HasMaxLength(100);
            builder.Property(v => v.Modelo).IsRequired().HasMaxLength(100);
            builder.Property(v => v.AnoFabricacao).IsRequired();
            builder.Property(v => v.Quilometragem).IsRequired();
            builder.Property(v => v.Combustivel).IsRequired();
            builder.Property(v => v.Status).IsRequired();
            builder.Property(v => v.CategoriaMinimaCNH).IsRequired().HasDefaultValue(Domain.Enums.CategoriaCNH.B).HasSentinel((Domain.Enums.CategoriaCNH)0);
            builder.Property(v => v.VencimentoIPVA);
            builder.Property(v => v.VencimentoLicenciamento);
            builder.Property(v => v.VencimentoSeguro);
            builder.Ignore(v => v.DocumentacaoRegular);
            builder.Ignore(v => v.DocumentosProximosVencimento);

            builder.Property(v => v.Placa)
                .HasConversion(
                    p => (string)p,
                    s => (Placa)s)
                .IsRequired()
                .HasMaxLength(7);

            builder.HasIndex(v => new { v.EmpresaId, v.Placa }).IsUnique();

            builder.HasMany(v => v.Manutencoes)
                .WithOne(m => m.Veiculo)
                .HasForeignKey(m => m.VeiculoId);

            builder.HasMany(v => v.Abastecimentos)
                .WithOne(a => a.Veiculo)
                .HasForeignKey(a => a.VeiculoId);
        }
    }
}
