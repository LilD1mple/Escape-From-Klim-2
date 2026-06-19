using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Settings.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Zenject;

namespace EFK2.Features.Settings.Exiters
{
	public class MainMenuSettingsExiter : MonoBehaviour
	{
		[SerializeField] private UnityEvent _confirmExit;

		private bool _hasUnsavedChanges = false;

		private ISettingsService _settingsService;
		private IDialogService _dialogService;
		private ILocalizationService _localizationService;

		private const string Title = "UnsavedChangesDialogTitle";
		private const string Message = "UnsavedChangesDialogDescription";
		private const string ConfirmButtonText = "UnsavedChangesDialogConfirm";
		private const string RejectButtonText = "UnsavedChangesDialogReject";

		private void OnEnable()
		{
			_settingsService.UnsavedChangesStateChange += OnUnsavedChangesStateChanged;
		}

		private void OnDisable()
		{
			_settingsService.UnsavedChangesStateChange -= OnUnsavedChangesStateChanged;
		}

		[Inject]
		public void Construct(ISettingsService settingsService, IDialogService dialogService, ILocalizationService localizationService)
		{
			_settingsService = settingsService;
			_localizationService = localizationService;
			_dialogService = dialogService;
		}

		public void TryExitFromSettings()
		{
			if (_hasUnsavedChanges)
			{
				ShowConfirmationDialog();

				return;
			}

			_confirmExit?.Invoke();
		}

		private void ShowConfirmationDialog()
		{
			string title = GetLocalizedValue(Title);
			string decription = GetLocalizedValue(Message);
			string confirmButtonText = GetLocalizedValue(ConfirmButtonText);
			string rejectButtonText = GetLocalizedValue(RejectButtonText);

			var request = new ConfirmationRequest
			(
				title,
				decription,
				new List<DialogAction>()
				{
					new DialogAction(rejectButtonText, null),
					new DialogAction(confirmButtonText, RevertAllChanges)
				}
			);

			_dialogService.Request(request);
		}

		private string GetLocalizedValue(string key)
		{
			return _localizationService.GetLocalizedValue(key);
		}

		private void RevertAllChanges()
		{
			_settingsService.RevertAllUnsavedChanges();
			_confirmExit?.Invoke();
		}

		private void OnUnsavedChangesStateChanged(bool state)
		{
			_hasUnsavedChanges = state;
		}
	}
}