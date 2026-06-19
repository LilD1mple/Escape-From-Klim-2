using EFK2.Core.Localization.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.Settings.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Settings.Exiters
{
	public class PauseSettingsExiter : MonoBehaviour
	{
		private bool _hasUnsavedChanges;

		private PauseService _pauseService;

		private ISettingsService _settingsService;
		private IDialogService _dialogService;
		private ILocalizationService _localizationService;

		private const string Title = "UnsavedChangesDialogTitle";
		private const string Message = "UnsavedChangesDialogDescription";
		private const string ConfirmButtonText = "UnsavedChangesDialogConfirm";
		private const string RejectButtonText = "UnsavedChangesDialogReject";

		[Inject]
		public void Construct(
			PauseService pauseService, ISettingsService settingsService, IDialogService dialogService,
			ILocalizationService localizationService)
		{
			_pauseService = pauseService;
			_settingsService = settingsService;
			_dialogService = dialogService;
			_localizationService = localizationService;
		}

		private void OnEnable()
		{
			_pauseService.UnpauseRequest += HandleUnpauseRequest;
			_settingsService.UnsavedChangesStateChange += OnUnsavedChangesStateChanged;
		}

		private void OnDisable()
		{
			_pauseService.UnpauseRequest -= HandleUnpauseRequest;
			_settingsService.UnsavedChangesStateChange -= OnUnsavedChangesStateChanged;
		}

		private bool HandleUnpauseRequest()
		{
			if (_settingsService.HasUnsavedChanges)
			{
				ShowUnsavedChangesPopup();

				return false;
			}

			return true;
		}

		private void ShowUnsavedChangesPopup()
		{
			if (_hasUnsavedChanges == false)
				return;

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
			_pauseService.SetPause(false);
		}

		private void OnUnsavedChangesStateChanged(bool state)
		{
			_hasUnsavedChanges = state;
		}
	}
}