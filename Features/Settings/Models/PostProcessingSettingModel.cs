using EFK2.Features.Graphics.PostProcess.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;

namespace EFK2.Features.Settings.Models
{
	public sealed class PostProcessingSettingModel : ISettingModel<bool>
	{
		private bool _appliedValue;

		public event Action<bool> OnValueChanged;
		public event Action OnApplied;

		private readonly IPostProcessService _postProcessService;

		public PostProcessingSettingModel(string key, IPostProcessService postProcessService, bool defaultValue = true)
		{
			Key = key;
			_postProcessService = postProcessService;
			DefaultValue = defaultValue;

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
			_postProcessService.SetPostProcessEnable(Value);
			_appliedValue = Value;
			OnApplied?.Invoke();
		}

		public void RevertChanges()
		{
			SetValue(_appliedValue);
		}

		public void ResetToDefault()
		{
			SetValue(true);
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
