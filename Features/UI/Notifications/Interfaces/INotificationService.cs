using System.Collections.Generic;

namespace EFK2.Features.UI.Notifications.Interfaces
{
	public interface INotificationService
	{
		void AddNotification(string notificationKey);
		IReadOnlyCollection<string> RetrieveAndClearPendingNotifications();
	}
}
