using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Launch.Interfaces;
using EFK2.Features.Difficulties.Data;
using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.Difficulties.Provider.Interfaces;
using EFK2.Features.GameFlow.GameBootstrap.Interfaces;
using EFK2.Features.Progression;
using Zenject;

namespace EFK2.Features.GameFlow.GameBootstrap
{
	public sealed class GameBootstrapper : IGameBootstrapper
	{
		private readonly IDialogLaunchService _dialogLaunchService;
		private readonly IDifficultService _difficultService;
		private readonly IDifficultConfigurationLoader _difficultConfigurationLoader;

		private const int StartDialogIndex = 0;

		[Inject]
		public GameBootstrapper(IDialogLaunchService dialogLaunchService, IDifficultService difficultService, IDifficultConfigurationLoader difficultConfigurationLoader)
		{
			_dialogLaunchService = dialogLaunchService;
			_difficultService = difficultService;
			_difficultConfigurationLoader = difficultConfigurationLoader;
		}

		public void BootstrapFromSave(ProgressData data)
		{
			BootstrapFromSaveInternalAsync(data).Forget();
		}

		public void BootstrapNewGame(string difficultName)
		{
			BootstrapNewGameInternalAsync(difficultName).Forget();
		}

		private async UniTaskVoid BootstrapFromSaveInternalAsync(ProgressData data)
		{
			var config = await _difficultConfigurationLoader.LoadDifficultAsync(data.DifficultName);

			if (config == null)
				return;

			LoadDialogByIndex(data.DialogIndex, config);
		}

		private async UniTaskVoid BootstrapNewGameInternalAsync(string difficultyName)
		{
			var config = await _difficultConfigurationLoader.LoadDifficultAsync(difficultyName);

			if (config == null)
				return;

			LoadDialogByIndex(StartDialogIndex, config);
		}

		private void LoadDialogByIndex(int dialogIndex, DifficultLevelConfiguration levelConfiguration)
		{
			_difficultService.SetLevelDifficult(levelConfiguration);

			_dialogLaunchService.LaunchDialog(dialogIndex);
		}
	}
}
