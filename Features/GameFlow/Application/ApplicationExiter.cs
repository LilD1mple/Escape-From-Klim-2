using EFK2.Core.Localization.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace EFK2.Features.GameFlow.App
{
	public class ApplicationExiter : MonoBehaviour
	{
		private IDialogService _dialogService;
		private ILocalizationService _localizationService;

		private const string Title = "ExitFromApplicationDialogTitle";
		private const string Message = "ExitFromApplicationDialogMessage";
		private const string ConfirmButtonText = "ExitFromApplicationDialogConfirm";
		private const string RejectButtonText = "ExitFromApplicationDialogReject";

		[Inject]
		public void Construct(IDialogService dialogService, ILocalizationService localizationService)
		{
			_dialogService = dialogService;
			_localizationService = localizationService;
		}

		public void TryExitFromGame()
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
					new DialogAction(confirmButtonText, ExitFromApplication)
				}
			);

			_dialogService.Request(request);
		}

		private string GetLocalizedValue(string key)
		{
			return _localizationService.GetLocalizedValue(key);
		}

		private void ExitFromApplication()
		{
			Application.Quit();
		}
	}
}