using EFK2.Features.Graphics.AntiAliasing.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;

namespace EFK2.Features.Settings.Models
{
	public sealed class AntiAliasingSettingModel : ISettingModel<int>
	{
		private int _appliedValue;

		public event Action<int> OnValueChanged;
		public event Action OnApplied;

		private readonly IAntiAliasingService _aliasingService;

		private readonly Dictionary<int, AntialiasingMode> _modes = new()
		{
			{ 0, AntialiasingMode.None },
			{ 1, AntialiasingMode.FastApproximateAntialiasing },
			{ 2, AntialiasingMode.SubpixelMorphologicalAntiAliasing }
		};

		public AntiAliasingSettingModel(string key, IAntiAliasingService aliasingService, int defaultValue = 1)
		{
			Key = key;
			_aliasingService = aliasingService;
			DefaultValue = defaultValue;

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
			if (_modes.TryGetValue(Value, out var mode))
			{
				_aliasingService.SetAntiAliasingMode(mode);
				_appliedValue = Value;
				OnApplied?.Invoke();
			}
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
