using EFK2.Core.Extensions;
using EFK2.Features.Audio.Player.SFX;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Audio
{
	public class SFXPlayerInstaller : MonoInstaller
	{
		[SerializeField] private AssetReferenceGameObject _sfxReference;

		public override void InstallBindings()
		{
			BindPlayer();
		}

		private void BindPlayer()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<SFXPlayer>(_sfxReference);
		}
	}
}
