using EFK2.Features.Settings.Interfaces;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFK2.Features.Settings.Presenters
{
	public class SliderSettingPresenter : MonoBehaviour, ISettingPresenter<float>
	{
		[Header("Source")]
		[SerializeField] private Slider _slider;

		[Header("Key")]
		[SerializeField, SettingsKeys] private string _key;

		private ISettingModel<float> _model;

		public string SettingKey => _key;
		public bool IsBound => _model != null;

		private Action<float, float, float> _onValueChange;

		public event Action<float, float, float> ValueChange
		{
			add
			{
				_onValueChange += value;

				if (IsBound)
				{
					value.Invoke(_model.Value, _slider.minValue, _slider.maxValue);
				}
			}
			remove
			{
				_onValueChange -= value;
			}
		}

		public void Bind(ISettingModel<float> model)
		{
			_model = model;

			_model.OnValueChanged += UpdateSliderValue;
			_slider.onValueChanged.AddListener(OnSliderValueChanged);

			UpdateSliderValue(model.Value);
		}

		public void Unbind()
		{
			if (_model == null)
				return;

			_model.OnValueChanged -= UpdateSliderValue;
			_slider.onValueChanged.RemoveListener(OnSliderValueChanged);
			_model = null;
		}

		private void OnSliderValueChanged(float uiValue)
		{
			_model.SetValue(uiValue);
		}

		private void UpdateSliderValue(float modelValue)
		{
			_slider.value = modelValue;

			_onValueChange?.Invoke(modelValue, _slider.minValue, _slider.maxValue);
		}
	}
}
