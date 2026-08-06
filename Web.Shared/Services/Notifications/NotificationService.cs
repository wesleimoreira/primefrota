namespace Web.Shared.Services.Notifications {

    public class NotificationService : INotificationService {
        public int UnreadCount { get; private set; }
        public event Action? OnCountChanged;

        public void IncrementUnread() {
            UnreadCount++;
            OnCountChanged?.Invoke();
        }

        public void ResetUnread() {
            UnreadCount = 0;
            OnCountChanged?.Invoke();
        }

        public void SetCount(int count) {
            UnreadCount = count;
            OnCountChanged?.Invoke();
        }
    }
}
