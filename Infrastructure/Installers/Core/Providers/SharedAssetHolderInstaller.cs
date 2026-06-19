using EFK2.Core.Extensions;
using EFK2.Core.Providers.Asset.Distributor;
using EFK2.Core.Providers.Asset.Holder;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class SharedAssetHolderInstaller : MonoInstaller
	{
		[SerializeField] private AssetReference _volumeProfileReference;
		[SerializeField] private AssetReference _audioMixerReference;

		public override void InstallBindings()
		{
			BindAssetHolders();

			BindDistributor();
		}

		private void BindAssetHolders()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<SharedAssetHolder<VolumeProfile>>(_volumeProfileReference);

			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<SharedAssetHolder<AudioMixer>>(_audioMixerReference);
		}

		private void BindDistributor()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AssetDistributor>();
		}
	}
}
