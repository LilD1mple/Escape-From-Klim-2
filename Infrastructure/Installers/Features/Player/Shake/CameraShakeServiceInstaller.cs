using EFK2.Core.Extensions;
using EFK2.Features.Player.Shake;
using EFK2.Features.Player.Shake.Provider;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class CameraShakeServiceInstaller : MonoInstaller
	{
		[SerializeField] private AssetReferenceT<CameraShakePreset> _presetReference;

		public override void InstallBindings()
		{
			BindShakePresetProvider();

			BindShakeService();
		}

		private void BindShakePresetProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableShakePresetProvider>();
		}

		private void BindShakeService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<CameraShakeService>(_presetReference);
		}
	}
}
