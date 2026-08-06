namespace Web.Shared.Services.Notifications {

    public interface INotificationService {
        int UnreadCount { get; }
        event Action? OnCountChanged;
        void IncrementUnread();
        void ResetUnread();
        void SetCount(int count);
    }
}
