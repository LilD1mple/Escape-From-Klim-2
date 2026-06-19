using EFK2.Features.Player.Inputs.Mouse.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;

namespace EFK2.Features.Settings.Models
{
	public sealed class MouseSensitivitySettingModel : ISettingModel<float>
	{
		private float _appliedValue;

		public event Action<float> OnValueChanged;
		public event Action OnApplied;

		private readonly IMouseSensitivityService _mouseSensitivityService;

		public MouseSensitivitySettingModel(string key, IMouseSensitivityService mouseSensitivityService, float defaultValue = 3f)
		{
			Key = key;
			_mouseSensitivityService = mouseSensitivityService;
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
			if (newValue <= 0f)
				throw new ArgumentOutOfRangeException(nameof(newValue));

			Value = newValue;
			OnValueChanged?.Invoke(Value);
		}

		public void Apply()
		{
			_mouseSensitivityService.SetMouseSensitivity(Value);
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
