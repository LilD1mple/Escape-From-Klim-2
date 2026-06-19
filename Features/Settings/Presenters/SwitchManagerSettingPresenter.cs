using EFK2.Features.Settings.Interfaces;
using Michsky.UI.Dark;
using UnityEngine;

namespace EFK2.Features.Settings.Presenters
{
	public class SwitchManagerSettingPresenter : MonoBehaviour, ISettingPresenter<bool>
	{
		[Header("Source")]
		[SerializeField] private SwitchManager _switchManager;

		[Header("State")]
		[SerializeField] private bool _invertState = false;

		[Header("Key")]
		[SerializeField, SettingsKeys] private string _key;

		private ISettingModel<bool> _model;

		public string SettingKey => _key;
		public bool IsBound => _model != null;

		public void Bind(ISettingModel<bool> model)
		{
			_model = model;

			_model.OnValueChanged += UpdateSwitchState;

			UpdateSwitchState(model.Value);

			_switchManager.EnableChange += OnSwitchValueChanged;
		}

		public void Unbind()
		{
			if (_model == null)
				return;

			_model.OnValueChanged -= UpdateSwitchState;

			_switchManager.EnableChange -= OnSwitchValueChanged;

			_model = null;
		}

		private void OnSwitchValueChanged(bool uiValue)
		{
			_model.SetValue(_invertState ? !uiValue : uiValue);
		}

		private void UpdateSwitchState(bool modelValue)
		{
			bool targetUiState = _invertState ? !modelValue : modelValue;

			if (_switchManager.isOn != targetUiState)
			{
				_switchManager.isOn = targetUiState;
				_switchManager.AnimateSwitch();
			}
		}
	}
}
