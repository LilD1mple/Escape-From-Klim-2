using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace EFK2.Features.Combat.PostEffects
{
	public class ExplosivePostEffect : ProjectilePostEffect
	{
		[Header("Effect Components")]
		[SerializeField] private Light _explosiveFlashLight;

		private const float BrightFlashValue = 2f;
		private const float BrightFlashAnimationDuration = 0f;
		private const float DefaultLightIntensityValue = 0f;

		protected override void OnPostEffectStarted()
		{
			AnimateLightFlash().Forget();
		}

		private async UniTaskVoid AnimateLightFlash()
		{
			await _explosiveFlashLight.DOIntensity(BrightFlashValue, BrightFlashAnimationDuration);

			await _explosiveFlashLight.DOIntensity(DefaultLightIntensityValue, EffectDuration);
		}
	}
}