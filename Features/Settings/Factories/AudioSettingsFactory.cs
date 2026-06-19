using EFK2.Features.Audio.Interfaces;
using EFK2.Features.Settings.Interfaces;
using EFK2.Features.Settings.Models;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.Settings.Factories
{
	public sealed class AudioSettingsFactory : ISettingModelFactory
	{
		private readonly IAudioSettingsService _audioMixerService;

		private const float MasterDefaultVolume = 1f;
		private const float MusicDefaultVolume = 1f;
		private const float SoundsDefaultVolume = 1f;

		[Inject]
		public AudioSettingsFactory(IAudioSettingsService audioMixerService)
		{
			_audioMixerService = audioMixerService;
		}

		public IEnumerable<ISettingModel> CreateModels()
		{
			yield return new AudioSettingModel(SettingsKeys.MasterAudioKey, _audioMixerService, MasterDefaultVolume);
			yield return new AudioSettingModel(SettingsKeys.MusicAudioKey, _audioMixerService, MusicDefaultVolume);
			yield return new AudioSettingModel(SettingsKeys.SoundsAudioKey, _audioMixerService, SoundsDefaultVolume);
		}
	}
}
