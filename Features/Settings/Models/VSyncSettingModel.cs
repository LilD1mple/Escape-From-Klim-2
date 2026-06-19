using EFK2.Features.Graphics.Quality.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;

namespace EFK2.Features.Settings.Models
{
	public sealed class VSyncSettingModel : ISettingModel<bool>
	{
		private bool _appliedValue;

		private readonly IQualityService _qualityService;

		public event Action<bool> OnValueChanged;
		public event Action OnApplied;

		public VSyncSettingModel(IQualityService qualityService, string key, bool defaultValue = true)
		{
			Key = key;
			DefaultValue = defaultValue;
			_qualityService = qualityService;

			_appliedValue = DefaultValue;
			Value = DefaultValue;
		}

		public string Key { get; }
		public bool Value { get; private set; }
		public bool DefaultValue { get; }

		public bool IsDirty => Value != _appliedValue;

		public void SetValue(bool newValue)
		{
			if (Value == newValue)
				return;

			Value = newValue;
			OnValueChanged?.Invoke(Value);
		}

		public void Apply()
		{
			_qualityService.SetVSync(Value);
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
			bool initialValue;

			if (loadedValue is bool value)
			{
				initialValue = value;
			}
			else if (loadedValue != null && bool.TryParse(loadedValue.ToString(), out bool parsedValue))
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
