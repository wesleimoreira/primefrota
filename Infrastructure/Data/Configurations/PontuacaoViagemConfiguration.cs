using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class PontuacaoViagemConfiguration : IEntityTypeConfiguration<PontuacaoViagem> {
        public void Configure(EntityTypeBuilder<PontuacaoViagem> builder) {
            builder.HasKey(p => p.Id);

            builder.HasIndex(p => p.ViagemId).IsUnique();
            builder.HasIndex(p => p.MotoristaId);

            builder.HasOne(p => p.Viagem)
                .WithOne()
                .HasForeignKey<PontuacaoViagem>(p => p.ViagemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Motorista)
                .WithMany()
                .HasForeignKey(p => p.MotoristaId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
