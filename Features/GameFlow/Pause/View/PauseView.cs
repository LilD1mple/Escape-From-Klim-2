using Cysharp.Threading.Tasks;
using EFK2.Features.GameFlow.Pause.Interfaces;
using System.Threading;
using UnityEngine;
using Zenject;

namespace EFK2.Features.GameFlow.Pause.View
{
	public class PauseView : MonoBehaviour, IPauseable
	{
		[SerializeField] private CanvasGroup _pauseCanvasGroup;
		[SerializeField] private float _duration;

		[Inject] private readonly PauseService _pauseService;

		private CancellationTokenSource _cancellationSource;

		private void Awake()
		{
			_pauseService.Register(this);
		}

		private void OnDestroy()
		{
			DisposeToken();

			_pauseService.Unregister(this);
		}

		public void SetPause(bool isPaused)
		{
			SwitchPauseState(isPaused);
		}

		private void SwitchPauseState(bool isPaused)
		{
			DisposeToken();

			_cancellationSource = new CancellationTokenSource();

			AnimateFadeAsync(isPaused, _cancellationSource.Token).Forget();
		}

		private async UniTask AnimateFadeAsync(bool isPaused, CancellationToken cancellationToken)
		{
			try
			{
				float startAlpha = _pauseCanvasGroup.alpha;
				float targetAlpha = isPaused ? 1f : 0f;

				if (isPaused)
				{
					_pauseCanvasGroup.gameObject.SetActive(true);
				}

				float elapsedTime = 0f;

				while (elapsedTime < _duration)
				{
					cancellationToken.ThrowIfCancellationRequested();

					elapsedTime += Time.unscaledDeltaTime;
					float progress = Mathf.Clamp01(elapsedTime / _duration);

					_pauseCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, progress);

					await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken);
				}

				_pauseCanvasGroup.alpha = targetAlpha;

				if (isPaused == false)
				{
					_pauseCanvasGroup.gameObject.SetActive(false);
				}
			}
			catch (System.OperationCanceledException)
			{
			}
		}

		private void DisposeToken()
		{
			_cancellationSource?.Cancel();
			_cancellationSource?.Dispose();

			_cancellationSource = null;
		}
	}
}