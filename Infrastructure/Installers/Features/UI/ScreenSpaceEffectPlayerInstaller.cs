using EFK2.Core.Extensions;
using EFK2.Features.UI.HUD.ScreenEffect;
using EFK2.Features.UI.HUD.ScreenEffect.Data;
using EFK2.Features.UI.HUD.ScreenEffect.Provider;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.UI
{
	public class ScreenSpaceEffectPlayerInstaller : MonoInstaller
	{
		[Header("UI")]
		[SerializeField] private Image _impactImage;
		[SerializeField] private CanvasGroup _impactCanvasGroup;

		[Header("References")]
		[SerializeField] private AssetReferenceT<ScreenSpaceEffectDefinition> _damageEffectRef;
		[SerializeField] private AssetReferenceT<ScreenSpaceEffectDefinition> _healEffectRef;
		[SerializeField] private AssetReferenceT<ScreenSpaceEffectDefinition> _speedBuffEffectRef;

		public override void InstallBindings()
		{
			BindProvider();

			BindListener();

			BindPlayer();
		}

		private void BindProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableScreenSpaceEffectProvider>();
		}

		private void BindListener()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<PlayerEffectListener>(_damageEffectRef, _healEffectRef, _speedBuffEffectRef);
		}

		private void BindPlayer()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<ScreenSpaceEffectPlayer>(_impactImage, _impactCanvasGroup);
		}
	}
}
