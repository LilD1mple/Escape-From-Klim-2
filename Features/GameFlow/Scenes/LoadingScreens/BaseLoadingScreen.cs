using Cysharp.Threading.Tasks;
using UnityEngine;

namespace EFK2.Features.GameFlow.Scenes.LoadingScreens
{
	[SelectionBase]
	public abstract class BaseLoadingScreen : MonoBehaviour
	{
		[Header("Source")]
		[SerializeField] private CanvasGroup _canvasGroup;

		[Header("Settings")]
		[SerializeField] private float _appearingSpeed;
		[SerializeField] private float _disappearingSpeed;

		private const float AppearedScreenAlpha = 1f;
		private const float DisappearedScreenAlpha = 0f;

		public virtual async UniTask Show()
		{
			_canvasGroup.alpha = DisappearedScreenAlpha;

			gameObject.SetActive(true);

			while (_canvasGroup.alpha < AppearedScreenAlpha)
			{
				_canvasGroup.alpha += Time.unscaledDeltaTime * _appearingSpeed;
				await UniTask.Yield();
			}

			_canvasGroup.alpha = AppearedScreenAlpha;
		}

		public virtual async UniTask Hide()
		{
			while (_canvasGroup.alpha > DisappearedScreenAlpha)
			{
				_canvasGroup.alpha -= Time.unscaledDeltaTime * _disappearingSpeed;
				await UniTask.Yield();
			}

			_canvasGroup.alpha = DisappearedScreenAlpha;

			gameObject.SetActive(false);
		}

		public virtual void OnLoadingScreenCreated() { }
		public virtual void SetProgress(float progress) { }
	}
}
