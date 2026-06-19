using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;

namespace EFK2.Features.Settings.Models
{
	public sealed class LanguageSettingModel : ISettingModel<int>
	{
		private int _appliedValue;

		private readonly ILocalizationService _localizationService;

		public event Action<int> OnValueChanged;
		public event Action OnApplied;

		public LanguageSettingModel(string key, ILocalizationService localizationService, int defaultValue = 1)
		{
			Key = key;
			DefaultValue = defaultValue;
			_localizationService = localizationService;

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
			_localizationService.SetLanguage(Value);
			_appliedValue = Value;
			OnApplied?.Invoke();
		}

		public void ResetToDefault()
		{
			SetValue(DefaultValue);
		}

		public void RevertChanges()
		{
			SetValue(_appliedValue);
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
