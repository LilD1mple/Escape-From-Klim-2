using EFK2.Features.Settings.Interfaces;
using UnityEngine;
using UnityEngine.UI;

namespace EFK2.Features.Settings.Presenters
{
	public class ToggleSettingPresenter : MonoBehaviour, ISettingPresenter<bool>
	{
		[Header("UI")]
		[SerializeField] private Toggle _toggle;

		[Header("Key")]
		[SerializeField, SettingsKeys] private string _key;

		private ISettingModel<bool> _model;

		public string SettingKey => _key;
		public bool IsBound => _model != null;

		public void Bind(ISettingModel<bool> model)
		{
			_model = model;

			_model.OnValueChanged += UpdateToggleValue;
			_toggle.onValueChanged.AddListener(OnToggleValueChanged);

			UpdateToggleValue(model.Value);
		}

		public void Unbind()
		{
			if (_model == null)
				return;

			_model.OnValueChanged -= UpdateToggleValue;

			_toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
			_model = null;
		}

		private void OnToggleValueChanged(bool uiValue)
		{
			_model.SetValue(uiValue);
		}

		private void UpdateToggleValue(bool modelValue)
		{
			_toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
			_toggle.isOn = modelValue;
			_toggle.onValueChanged.AddListener(OnToggleValueChanged);
		}
	}
}
