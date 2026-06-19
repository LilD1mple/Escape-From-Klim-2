using EFK2.Core.Localization.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Scenes.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Settings
{
	public class GameExiter : MonoBehaviour
	{
		[SerializeField] private AssetReference _mainMenuSceneReference;

		private PauseService _pauseService;

		private IDialogService _dialogService;
		private ISceneLoaderService _sceneLoaderService;
		private ILocalizationService _localizationService;

		private const string Title = "PauseExitFromGameTitle";
		private const string Message = "PauseExitFromGameMessage";
		private const string ConfirmButtonText = "PauseExitFromGameConfirm";
		private const string RejectButtonText = "PauseExitFromGameReject";

		[Inject]
		public void Construct(ISceneLoaderService sceneLoaderService, ILocalizationService localizationService, IDialogService dialogService, PauseService pauseService)
		{
			_sceneLoaderService = sceneLoaderService;
			_dialogService = dialogService;
			_pauseService = pauseService;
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
					new DialogAction(confirmButtonText, ExitFromGame)
				}
			);

			_dialogService.Request(request);
		}

		private string GetLocalizedValue(string key)
		{
			return _localizationService.GetLocalizedValue(key);
		}

		private void ExitFromGame()
		{
			_pauseService.SetPause(false);

			_sceneLoaderService.LoadScene(_mainMenuSceneReference);
		}
	}
}