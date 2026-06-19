using Cysharp.Threading.Tasks;
using DG.Tweening;
using EFK2.Features.Dialogs.Scenes.Background.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.Dialogs.Scenes.Background
{
	public sealed class BackgroundViewer : IBackgroundViewer
	{
		private Image _currentActiveBackground;
		private Image _fadingInBackground;

		[Inject]
		public BackgroundViewer(Image currentActiveBackground, Image fadingInBackground)
		{
			_currentActiveBackground = currentActiveBackground;
			_fadingInBackground = fadingInBackground;
		}

		public void SetBackground(Sprite newBackground, float duration)
		{
			SetBackgroundAsync(newBackground, duration).Forget();
		}

		private async UniTask SetBackgroundAsync(Sprite newBackground, float duration)
		{
			if (_currentActiveBackground.sprite == newBackground)
			{
				return;
			}

			_fadingInBackground.sprite = newBackground;

			var fadeOutTask = _currentActiveBackground.DOFade(0f, duration).ToUniTask();
			var fadeInTask = _fadingInBackground.DOFade(1f, duration).ToUniTask();

			await UniTask.WhenAll(fadeOutTask, fadeInTask);

			(_fadingInBackground, _currentActiveBackground) = (_currentActiveBackground, _fadingInBackground);
		}
	}
}
