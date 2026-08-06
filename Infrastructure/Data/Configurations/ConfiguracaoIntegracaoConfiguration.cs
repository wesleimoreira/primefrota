using System.Text.Json;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations {
    public class ConfiguracaoIntegracaoConfiguration : IEntityTypeConfiguration<ConfiguracaoIntegracao> {
        public void Configure(EntityTypeBuilder<ConfiguracaoIntegracao> builder) {
            builder.HasKey(c => c.Id);

            builder.HasIndex(c => c.Tipo).IsUnique();

            builder.Property(c => c.Provedor).HasMaxLength(100).IsRequired();

            var dictComparer = new ValueComparer<Dictionary<string, string>>(
                (d1, d2) => d1 != null && d2 != null && d1.Count == d2.Count &&
                            d1.All(kv => d2.ContainsKey(kv.Key) && d2[kv.Key] == kv.Value),
                d => d.Aggregate(0, (a, kv) => HashCode.Combine(a, kv.Key.GetHashCode(), kv.Value.GetHashCode())),
                d => new Dictionary<string, string>(d));

            builder.Property(c => c.Configuracoes).HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions?)null)
                    ?? new Dictionary<string, string>(),
                dictComparer);
        }
    }
}
