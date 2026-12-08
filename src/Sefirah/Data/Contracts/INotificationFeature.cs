using Sefirah.Data.Models;

namespace Sefirah.Data.Contracts;

public interface INotificationFeature : IFeature
{
    Task HandleNotificationMessage(PairedDevice device, NotificationInfo notificationMessage);

    /// <summary>
    /// Single collection for the active device's notifications.
    /// </summary>
    ObservableCollection<Notification> Notifications { get; }

    void RemoveNotification(PairedDevice device, Notification notification);

    /// <summary>
    /// Toggles pin status for a notification in the active session
    /// </summary>
    void TogglePinNotification(Notification notification);

    /// <summary>
    /// Clears all notifications for the active session
    /// </summary>
    void ClearAllNotification();

    /// <summary>
    /// Re-reads stored notifications and asks the phone to re-send its currently active ones.
    /// </summary>
    Task RefreshNotificationsAsync();

    void ProcessReplyAction(PairedDevice device, string notificationKey, string replyResultKey, string replyText);
    void ProcessClickAction(PairedDevice device, string notificationKey, int actionIndex);
}
