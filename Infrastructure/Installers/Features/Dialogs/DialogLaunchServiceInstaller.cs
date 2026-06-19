using EFK2.Core.Extensions;
using EFK2.Features.Dialogs.Launch;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Dialogs
{
	public class DialogLaunchServiceInstaller : MonoInstaller
	{
		[SerializeField] private AssetReference _dialogSceneReference;

		public override void InstallBindings()
		{
			BindLaunchService();
		}

		private void BindLaunchService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<DialogLaunchService>(_dialogSceneReference);
		}
	}
}
