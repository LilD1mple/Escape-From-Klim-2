using EFK2.Core.Localization.Interfaces;
using EFK2.Features.UI.Notifications.Interfaces;
using System.Collections.Generic;
using System.Linq;
using Zenject;
using ZLinq;

namespace EFK2.Features.UI.Notifications
{
	public sealed class NotificationService : INotificationService
	{
		private ILocalizationService _localizationService;

		private readonly Queue<string> _pendingNotificationKeys = new();
		private readonly LazyInject<ILocalizationService> _lazyLocalizationService;

		[Inject]
		public NotificationService(LazyInject<ILocalizationService> lazyLocalizationService)
		{
			_lazyLocalizationService = lazyLocalizationService;
		}

		public void AddNotification(string notificationKey)
		{
			_pendingNotificationKeys.Enqueue(notificationKey);
		}

		public IReadOnlyCollection<string> RetrieveAndClearPendingNotifications()
		{
			_localizationService ??= _lazyLocalizationService.Value;

			var notificationsToShow = _pendingNotificationKeys
				.AsValueEnumerable()
				.Select(k => _localizationService.GetLocalizedValue(k))
				.ToList();

			_pendingNotificationKeys.Clear();
			return notificationsToShow;
		}
	}
}
