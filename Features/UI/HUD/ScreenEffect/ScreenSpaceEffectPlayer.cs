using DG.Tweening;
using EFK2.Features.Player.Shake.Intefaces;
using EFK2.Features.UI.HUD.ScreenEffect.Data;
using EFK2.Features.UI.HUD.ScreenEffect.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.UI.HUD.ScreenEffect
{
	public sealed class ScreenSpaceEffectPlayer : IScreenSpaceEffectPlayer
	{
		private readonly Image _impactImage;
		private readonly FadableGraphicGroup _impactCanvasGroup;

		private readonly Dictionary<object, Sequence> _activeSequences = new();

		private readonly ICameraShakeService _cameraShaker;

		[Inject]
		public ScreenSpaceEffectPlayer(ICameraShakeService cameraShaker, Image impactImage, CanvasGroup impactCanvasGroup)
		{
			_cameraShaker = cameraShaker;
			_impactImage = impactImage;
			_impactCanvasGroup = new FadableGraphicGroup(impactCanvasGroup);
		}

		public void PlayEffect(ScreenSpaceEffectDefinition effect)
		{
			if (effect.EnableShake)
			{
				_cameraShaker.Shake(effect.ShakeIntensity);
			}

			Sequence sequence = DOTween.Sequence();

			float targetAlpha = effect.TintColor.a;

			switch (effect.Target)
			{
				case TargetGraphic.Image:
					if (_impactImage == null)
						return;

					KillExistingSequence(_impactImage);

					AnimateImage(effect, sequence);

					_activeSequences[_impactImage] = sequence;
					break;

				case TargetGraphic.CanvasGroup:
					if (_impactCanvasGroup == null)
						return;

					KillExistingSequence(_impactCanvasGroup);
					AnimateCanvasGroup(effect, sequence, targetAlpha);

					_activeSequences[_impactCanvasGroup] = sequence;
					break;
			}
		}

		private void AnimateCanvasGroup(ScreenSpaceEffectDefinition effect, Sequence sequence, float targetAlpha)
		{
			_impactCanvasGroup.SetColor(effect.TintColor);

			sequence.Append(_impactCanvasGroup.DOFade(targetAlpha, effect.FadeInDuration).SetEase(effect.FadeEase));
			sequence.AppendInterval(effect.HoldDuration);
			sequence.Append(_impactCanvasGroup.DOFade(0f, effect.FadeOutDuration).SetEase(effect.FadeEase));
		}

		private void AnimateImage(ScreenSpaceEffectDefinition effect, Sequence sequence)
		{
			var startColor = effect.TintColor;
			startColor.a = 0f;
			_impactImage.color = startColor;

			sequence.Append(_impactImage.DOColor(effect.TintColor, effect.FadeInDuration).SetEase(effect.FadeEase));
			sequence.AppendInterval(effect.HoldDuration);

			var endColor = effect.TintColor;
			endColor.a = 0f;
			sequence.Append(_impactImage.DOColor(endColor, effect.FadeOutDuration).SetEase(effect.FadeEase));
		}

		private void KillExistingSequence(object target)
		{
			if (_activeSequences.TryGetValue(target, out var existingSequence))
			{
				existingSequence.Kill();
			}
		}
	}
}
