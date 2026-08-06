using System.Security.Cryptography;

namespace Domain.Entities {
    public class PasswordResetCode {
        public Guid Id { get; private set; }
        public string UserId { get; private set; } = string.Empty;
        public string Code { get; private set; } = string.Empty;
        public DateTime ExpiresAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UsedAt { get; private set; }

        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
        public bool IsUsed => UsedAt != null;
        public bool IsValid => !IsExpired && !IsUsed;

        private PasswordResetCode() { }

        public PasswordResetCode(string userId, int expirationMinutes = 10) {
            Id = Guid.NewGuid();
            UserId = userId;
            Code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
            CreatedAt = DateTime.UtcNow;
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);
        }

        public void MarkAsUsed() {
            UsedAt = DateTime.UtcNow;
        }
    }
}
