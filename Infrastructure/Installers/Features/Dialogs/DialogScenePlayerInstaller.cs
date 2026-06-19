using EFK2.Core.Extensions;
using EFK2.Features.Dialogs.Builder;
using EFK2.Features.Dialogs.Provider;
using EFK2.Features.Dialogs.Scenes.Background;
using EFK2.Features.Dialogs.Scenes.Orchestrator;
using EFK2.Features.Dialogs.Scenes.Player;
using EFK2.Features.Dialogs.Scenes.Preloader;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Dialogs
{
	public class DialogScenePlayerInstaller : MonoInstaller
	{
		[SerializeField] private Image _currentActiveBackground;
		[SerializeField] private Image _fadingInBackground;

		public override void InstallBindings()
		{
			BindDialogProvider();
			BindDialogAudioProvider();
			BindSpeakerProvider();
			BindSpeakerSpriteProvider();
			BindBackgroundSpriteProvider();

			BindPreloader();
			BindDialogBuilder();
			BindOrchestrator();
			BindBackgroundViewer();

			BindScenePlayer();
		}

		private void BindSpeakerSpriteProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AddressableSpeakerSpriteProvider>();
		}

		private void BindBackgroundSpriteProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AddressableBackgroundSpriteProvider>();
		}

		private void BindSpeakerProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AddressableSpeakerProvider>();
		}

		private void BindDialogProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AddressableDialogProvider>();
		}

		private void BindDialogAudioProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AddressableDialogAudioProvider>();
		}

		private void BindDialogBuilder()
		{
			Container.BindInterfacesAndSelfToSingleLazy<DialogModelBuilder>();
		}

		private void BindBackgroundViewer()
		{
			Container.BindInterfacesAndSelfToSingleLazyWithArguments<BackgroundViewer>(_currentActiveBackground, _fadingInBackground);
		}

		private void BindPreloader()
		{
			Container.BindInterfacesAndSelfToSingleLazy<DialogAssetPreloader>();
		}

		private void BindOrchestrator()
		{
			Container.BindInterfacesAndSelfToSingleLazy<DialogFlowOrchestrator>();
		}

		private void BindScenePlayer()
		{
			Container.BindInterfacesAndSelfToSingleLazy<DialogScenePlayer>();
		}
	}
}