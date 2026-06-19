using Cysharp.Threading.Tasks;
using EFK2.Features.UI.Tips;
using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.GameFlow.Scenes.LoadingScreens
{
	public class GameplayLoadingScreen : BaseLoadingScreen
	{
		[Header("Hints")]
		[SerializeField] private TMP_Text _tipText;
		[SerializeField] private TMP_Text _progressText;
		[SerializeField] private Image _loadingSpinner;
		[SerializeField] private float _tipChangeInterval = 5f;

		private CancellationTokenSource _cancellationTokenSource;

		[Inject] private readonly ITipService _tipService;

		public override async UniTask Show()
		{
			ChangeTipsAsync(_cancellationTokenSource.Token).Forget();

			await base.Show();
		}

		public override async UniTask Hide()
		{
			DisposeCancellationToken();

			await base.Hide();
		}

		public override void OnLoadingScreenCreated()
		{
			_cancellationTokenSource ??= new CancellationTokenSource();
		}

		public override void SetProgress(float progress)
		{
			_loadingSpinner.fillAmount = progress;

			_progressText.text = $"{Mathf.CeilToInt(progress * 100)}%";
		}

		private async UniTaskVoid ChangeTipsAsync(CancellationToken token)
		{
			while (token.IsCancellationRequested == false)
			{
				_tipText.text = _tipService.GetNextTip();

				await UniTask.Delay(TimeSpan.FromSeconds(_tipChangeInterval), cancellationToken: token);
			}
		}

		private void DisposeCancellationToken()
		{
			_cancellationTokenSource?.Cancel();
			_cancellationTokenSource?.Dispose();

			_cancellationTokenSource = null;
		}
	}
}