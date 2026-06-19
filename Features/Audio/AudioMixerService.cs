using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Holder.Interfaces;
using EFK2.Features.Audio.Interfaces;
using EFK2.Features.Settings;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using Zenject;

namespace EFK2.Features.Audio
{
	public sealed class AudioMixerService : IAudioSettingsService, IInitializable
	{
		private AudioMixer _audioMixer;

		private readonly ISharedAssetHolder<AudioMixer> _assetHolder;

		private readonly Dictionary<AudioGroup, string> _groupKeys = new()
		{
			{ AudioGroup.Master, SettingsKeys.MasterAudioKey },
			{ AudioGroup.Music, SettingsKeys.MusicAudioKey },
			{ AudioGroup.Sounds, SettingsKeys.SoundsAudioKey }
		};

		private const float MinDecibels = -80f;

		[Inject]
		public AudioMixerService(ISharedAssetHolder<AudioMixer> assetHolder)
		{
			_assetHolder = assetHolder;
		}

		public void Initialize()
		{
			LoadAudioMixerAsync().Forget();
		}

		public void SetNormalizedVolume(AudioGroup group, float normalizedValue)
		{
			if (_audioMixer == null || _groupKeys.TryGetValue(group, out var key) == false)
				return;

			normalizedValue = Mathf.Clamp01(normalizedValue);

			float decibels = (normalizedValue > 0.0001f)
				? Mathf.Log10(normalizedValue) * 20f
				: MinDecibels;

			_audioMixer.SetFloat(key, decibels);
		}

		public float GetNormalizedVolume(AudioGroup group)
		{
			if (_audioMixer == null || _groupKeys.TryGetValue(group, out var key) == false)
				return 0f;

			return _audioMixer.GetFloat(key, out float decibels) ? Mathf.Pow(10f, decibels / 20f) : 0f;
		}

		private async UniTask LoadAudioMixerAsync()
		{
			await _assetHolder.InitializationTask;

			_audioMixer = _assetHolder.Get();
		}
	}
}