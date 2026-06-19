using EFK2.Features.Audio;
using EFK2.Features.Audio.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;
using System.Collections.Generic;

namespace EFK2.Features.Settings.Models
{
	public sealed class AudioSettingModel : ISettingModel<float>
	{
		private float _appliedValue;

		private readonly IAudioSettingsService _audioSettingsService;

		private readonly Dictionary<string, AudioGroup> _audioGroupNames = new()
		{
			{ SettingsKeys.MasterAudioKey, AudioGroup.Master },
			{ SettingsKeys.MusicAudioKey, AudioGroup.Music },
			{ SettingsKeys.SoundsAudioKey, AudioGroup.Sounds },
		};

		public event Action<float> OnValueChanged;
		public event Action OnApplied;

		public AudioSettingModel(string key, IAudioSettingsService audioSettingsService, float defaultValue = 1f)
		{
			Key = key;
			_audioSettingsService = audioSettingsService;
			DefaultValue = defaultValue;

			_appliedValue = DefaultValue;
			Value = DefaultValue;
		}

		public string Key { get; }
		public float Value { get; private set; }
		public float DefaultValue { get; }

		public bool IsDirty => Math.Abs(Value - _appliedValue) > 0.001f;

		public void SetValue(float newValue)
		{
			if (MathF.Abs(Value - newValue) < 0.001f)
				return;

			Value = newValue;
			OnValueChanged?.Invoke(Value);
		}

		public void Apply()
		{
			_audioGroupNames.TryGetValue(Key, out AudioGroup group);

			_audioSettingsService.SetNormalizedVolume(group, Value);

			_appliedValue = Value;

			OnApplied?.Invoke();
		}

		public void RevertChanges()
		{
			SetValue(_appliedValue);
		}

		public void ResetToDefault()
		{
			SetValue(DefaultValue);
		}

		public void SetupWithValue(object loadedValue)
		{
			float initialValue;

			if (loadedValue is float value)
			{
				initialValue = value;
			}
			else if (loadedValue != null && float.TryParse(loadedValue.ToString(), out float parsedValue))
			{
				initialValue = parsedValue;
			}
			else
			{
				initialValue = DefaultValue;
			}

			Value = initialValue;
			_appliedValue = initialValue;

			Apply();

			OnValueChanged?.Invoke(Value);
		}
	}
}
