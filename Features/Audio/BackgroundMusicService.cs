using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Core.Providers.Asset.Holder.Interfaces;
using EFK2.Features.Audio.Interfaces;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace EFK2.Features.Audio
{
	public sealed class BackgroundMusicService : IMusicService, IInitializable, IDisposable
	{
		private CancellationTokenSource _fadeCancellationTokenSource;

		private readonly AudioGroup _mixerGroup;
		private readonly AudioSource _audioSource;

		private readonly ISharedAssetHolder<AudioMixer> _assetHolder;

		private const float AudioFullLevelValue = 1f;
		private const float AudioMutedValue = 0f;

		[Inject]
		public BackgroundMusicService(ISharedAssetHolder<AudioMixer> assetHolder, AudioSource audioSource, AudioGroup mixerGroup)
		{
			_assetHolder = assetHolder;
			_audioSource = audioSource;
			_mixerGroup = mixerGroup;
		}

		public void Initialize()
		{
			LoadAudioMixerGroupAsync().Forget();
		}

		public void Dispose()
		{
			CancelCurrentFade();
		}

		public void SetBackgroundMusic(AudioClip clip)
		{
			CancelCurrentFade();

			_audioSource.volume = AudioFullLevelValue;

			_audioSource.clip = clip;

			_audioSource.Play();
		}

		public void SetMuted(bool mute)
		{
			_audioSource.mute = mute;
		}

		public void SetLoop(bool loop)
		{
			_audioSource.loop = loop;
		}

		public void ResetMusic(float duration)
		{
			if (duration < 0)
				throw new ArgumentOutOfRangeException(nameof(duration));

			if (_audioSource == null)
				return;

			ResetMusicAsync(duration).Forget();
		}

		private async UniTaskVoid ResetMusicAsync(float duration)
		{
			CancelCurrentFade();

			var destroyToken = _audioSource.GetCancellationTokenOnDestroy();

			_fadeCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(destroyToken);
			var linkedToken = _fadeCancellationTokenSource.Token;

			try
			{
				await FadeAsync(AudioMutedValue, duration, linkedToken);

				if (linkedToken.IsCancellationRequested)
					return;

				_audioSource.Stop();
				_audioSource.clip = null;
			}
			catch (OperationCanceledException)
			{
				Debug.Log("Проигрывание музыки было отменено.");
			}
			finally
			{
				CancelCurrentFade();
			}
		}

		private async UniTask FadeAsync(float targetVolume, float duration, CancellationToken token)
		{
			if (_audioSource == null)
			{
				token.ThrowIfCancellationRequested();
				return;
			}

			float startVolume = _audioSource.volume;
			float elapsedTime = 0f;

			while (elapsedTime < duration)
			{
				token.ThrowIfCancellationRequested();

				elapsedTime += Time.deltaTime;
				float newVolume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / duration);
				_audioSource.volume = newVolume;

				await UniTask.Yield(PlayerLoopTiming.Update, token);
			}

			if (_audioSource != null)
			{
				_audioSource.volume = targetVolume;
			}
		}

		private async UniTask LoadAudioMixerGroupAsync()
		{
			await _assetHolder.InitializationTask;

			AudioMixer audioMixer = _assetHolder.Get();

			_audioSource.outputAudioMixerGroup = audioMixer.GetAudioGroup(_mixerGroup);
		}

		private void CancelCurrentFade()
		{
			_fadeCancellationTokenSource?.Cancel();
			_fadeCancellationTokenSource?.Dispose();

			_fadeCancellationTokenSource = null;
		}
	}
}