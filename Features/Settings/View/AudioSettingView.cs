using EFK2.Features.Settings.Presenters;
using TMPro;
using UnityEngine;

namespace EFK2.Features.Settings.View
{
	public class AudioSettingView : MonoBehaviour
	{
		[Header("Source")]
		[SerializeField] private SliderSettingPresenter _sliderSettingPresenter;

		[Header("View")]
		[SerializeField] private TMP_Text _percentageText;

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
			_percentageText.text = $"{GetSliderPercentage(value, minValue, maxValue)}%";
		}

		private int GetSliderPercentage(in float value, in float minValue, in float maxValue)
		{
			float percentage = (value - minValue) / (maxValue - minValue) * 100f;

			return Mathf.CeilToInt(percentage);
		}
	}
}