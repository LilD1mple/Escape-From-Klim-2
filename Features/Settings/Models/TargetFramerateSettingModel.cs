using EFK2.Features.Display.FPSCounter.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;
using System.Collections.Generic;

namespace EFK2.Features.Settings.Models
{
	public sealed class TargetFramerateSettingModel : ISettingModel<int>
	{
		private int _appliedValue;

		public event Action<int> OnValueChanged;
		public event Action OnApplied;

		private readonly IFPSCounterService _fpsCounterService;

		private readonly Dictionary<int, int> _indexToValueMap = new()
		{
			{ 0, -1 },
			{ 1, 30 },
			{ 2, 60 },
			{ 3, 90 },
			{ 4, 120 },
			{ 5, 150 },
			{ 6, 180 },
			{ 7, 240 }
		};

		public TargetFramerateSettingModel(string key, IFPSCounterService fpsCounterService, int defaultValue = 0)
		{
			Key = key;
			_fpsCounterService = fpsCounterService;
			DefaultValue = defaultValue;

			_appliedValue = DefaultValue;
			Value = DefaultValue;
		}

		public string Key { get; }
		public int Value { get; private set; }
		public int DefaultValue { get; }

		public bool IsDirty => Value != _appliedValue;

		public void SetValue(int newIndex)
		{
			if (Value == newIndex)
				return;

			Value = newIndex;
			OnValueChanged?.Invoke(Value);
		}

		public void Apply()
		{
			if (_indexToValueMap.TryGetValue(Value, out int fpsLimit))
			{
				_fpsCounterService.SetFPSLimit(fpsLimit);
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
