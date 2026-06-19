using EFK2.Features.Graphics.Quality.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;

namespace EFK2.Features.Settings.Models
{
	public sealed class GraphicsQualitySettingModel : ISettingModel<int>
	{
		private int _appliedValue;

		private readonly IQualityService _qualityService;

		public event Action<int> OnValueChanged;
		public event Action OnApplied;

		public GraphicsQualitySettingModel(IQualityService qualityService, string key, int defaultValue = 2)
		{
			Key = key;
			DefaultValue = defaultValue;
			_qualityService = qualityService;

			_appliedValue = DefaultValue;
			Value = DefaultValue;
		}

		public string Key { get; }
		public int Value { get; private set; }
		public int DefaultValue { get; }

		public bool IsDirty => Value != _appliedValue;

		public void SetValue(int newValue)
		{
			if (Value == newValue)
				return;

			Value = newValue;
			OnValueChanged?.Invoke(Value);
		}

		public void Apply()
		{
			_qualityService.SetQualityLevel(Value);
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
			int initialValue;

			if (loadedValue is int value)
			{
				initialValue = value;
			}
			else if (loadedValue != null && int.TryParse(loadedValue.ToString(), out int parsedValue))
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
