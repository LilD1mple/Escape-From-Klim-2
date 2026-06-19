using EFK2.Features.Dialogs.Launch.Interfaces;
using EFK2.Features.GameFlow.Scenes.Interfaces;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Dialogs.Launch
{
	public sealed class DialogLaunchService : IDialogLaunchService
	{
		private int _currentDialogIndex;

		private readonly ISceneLoaderService _sceneLoader;
		private readonly AssetReference _dialogSceneReference;

		[Inject]
		public DialogLaunchService(ISceneLoaderService sceneLoader, AssetReference dialogSceneReference)
		{
			_sceneLoader = sceneLoader;
			_dialogSceneReference = dialogSceneReference;
		}

		public int GetCurrentDialog()
		{
			return _currentDialogIndex;
		}

		public void LaunchDialog(int dialogIndex)
		{
			_currentDialogIndex = dialogIndex;
			_sceneLoader.LoadScene(_dialogSceneReference);
		}
	}
}
