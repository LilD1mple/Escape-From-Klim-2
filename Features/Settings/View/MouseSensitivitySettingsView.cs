using EFK2.Features.Settings.Presenters;
using System;
using TMPro;
using UnityEngine;

namespace EFK2.Features.Settings.View
{
	public class MouseSensitivitySettingsView : MonoBehaviour
	{
		[Header("Source")]
		[SerializeField] private SliderSettingPresenter _sliderSettingPresenter;

		[Header("UI")]
		[SerializeField] private TMP_Text _sensitivityText;

		private void Awake()
		{
			_sliderSettingPresenter.ValueChange += RefreshUI;
		}

		private void OnDestroy()
		{
			_sliderSettingPresenter.ValueChange -= RefreshUI;
		}

		private void RefreshUI(float value, float minValue, float maxValue)
		{
			_sensitivityText.text = $"{Math.Round(value, 1)}".Replace(',', '.');
		}
	}
}