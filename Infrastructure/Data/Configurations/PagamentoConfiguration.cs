using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class PagamentoConfiguration : IEntityTypeConfiguration<Pagamento> {
        public void Configure(EntityTypeBuilder<Pagamento> builder) {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.EmpresaId).IsRequired();
            builder.Property(p => p.Plano).IsRequired();
            builder.Property(p => p.Valor).IsRequired().HasPrecision(18, 2);
            builder.Property(p => p.Referencia).IsRequired().HasMaxLength(7);
            builder.Property(p => p.DataVencimento).IsRequired();
            builder.Property(p => p.DataPagamento);
            builder.Property(p => p.Status).IsRequired();
        }
    }
}
