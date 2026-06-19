using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;
using EFK2.Core.Localization.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.Notifications.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.UI.Notifications
{
	public class NotificationDispatcher : MonoBehaviour
	{
		private INotificationService _notifier;
		private ILocalizationService _localizationService;
		private IDialogService _dialogService;
		private ISceneInitializationAwaiter _sceneInitializationAwaiter;

		private const string AttentionLocalizationKey = "AttentionText";

		[Inject]
		public void Construct(ISceneInitializationAwaiter sceneInitializationAwaiter, INotificationService notifier, IDialogService dialogService, ILocalizationService localizationService)
		{
			_sceneInitializationAwaiter = sceneInitializationAwaiter;
			_notifier = notifier;
			_dialogService = dialogService;
			_localizationService = localizationService;
		}

		private void Start()
		{
			WaitForInitializationComplete().Forget();
		}

		private async UniTask WaitForInitializationComplete()
		{
			await _sceneInitializationAwaiter.Awaitable;

			ShowNotifications();
		}

		private void ShowNotifications()
		{
			var pendingNotifications = _notifier.RetrieveAndClearPendingNotifications();

			foreach (var notification in pendingNotifications)
			{
				string title = _localizationService.GetLocalizedValue(AttentionLocalizationKey);
				_dialogService.Request(new MessageRequest(title, notification));
			}
		}
	}
}
