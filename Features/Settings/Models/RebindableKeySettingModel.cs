using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;
using UnityEngine;

namespace EFK2.Features.Settings.Models
{
	public sealed class RebindableKeySettingModel : ISettingModel<KeyCode>
	{
		private KeyCode _appliedValue;

		public event Action<KeyCode> OnValueChanged;
		public event Action OnApplied;

		private readonly IKeyboardUpdateService _keyboardUpdateService;

		public RebindableKeySettingModel(string key, IKeyboardUpdateService keyboardUpdateService, KeyCode defaultValue)
		{
			Key = key;
			_keyboardUpdateService = keyboardUpdateService;
			DefaultValue = defaultValue;

			_appliedValue = DefaultValue;
			Value = DefaultValue;
		}

		public string Key { get; }
		public KeyCode Value { get; private set; }
		public KeyCode DefaultValue { get; }

		public bool IsDirty => Value != _appliedValue;

		public void SetValue(KeyCode newValue)
		{
			if (Value == newValue)
				return;

			Value = newValue;
			OnValueChanged?.Invoke(Value);
		}

		public void Apply()
		{
			_keyboardUpdateService.SetKey(Key, Value);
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
			KeyCode initialValue;

			if (loadedValue is KeyCode keyCode)
			{
				initialValue = keyCode;
			}
			else if (loadedValue != null && Enum.TryParse(typeof(KeyCode), loadedValue.ToString(), out var result))
			{
				initialValue = (KeyCode)result;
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
