using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Settings.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Settings
{
	public class SettingsReseter : MonoBehaviour
	{
		private ISettingsService _settingsService;

		private IDialogService _dialogService;
		private ILocalizationService _localizationService;

		private const string Title = "ResetDialogTitle";
		private const string Message = "ResetDialogDescription";
		private const string ConfirmButtonText = "ResetDialogConfirm";
		private const string RejectButtonText = "ResetDialogReject";

		[Inject]
		public void Construct(ISettingsService settingsService, IDialogService dialogService, ILocalizationService localizationService)
		{
			_settingsService = settingsService;
			_dialogService = dialogService;
			_localizationService = localizationService;
		}

		public void TryResetAllSettings()
		{
			ShowConfirmationDialog();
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
					new DialogAction(confirmButtonText, ResetAllSettings)
				}
			);

			_dialogService.Request(request);
		}

		private string GetLocalizedValue(string key)
		{
			return _localizationService.GetLocalizedValue(key);
		}

		private void ResetAllSettings()
		{
			_settingsService.ResetAllSettings();
		}
	}
}
