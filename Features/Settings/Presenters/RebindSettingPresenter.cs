using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Settings.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.Settings.Presenters
{
	public class RebindSettingPresenter : MonoBehaviour, ISettingPresenter<KeyCode>
	{
		[Header("UI Components")]
		[SerializeField] private Button _rebindButton;
		[SerializeField] private TMP_Text _keyText;

		[Header("Key")]
		[SerializeField, SettingsKeys] private string _key;

		private ISettingModel<KeyCode> _model;

		private IKeyboardInputRebindService _rebindService;

		private const string WaitingForInputText = "...";

		public string SettingKey => _key;
		public bool IsBound => _model != null;

		[Inject]
		public void Construct(IKeyboardInputRebindService rebindService)
		{
			_rebindService = rebindService;
		}

		public void Bind(ISettingModel<KeyCode> model)
		{
			_model = model;

			_model.OnValueChanged += UpdateKeyText;
			_rebindService.OnRebindStarted += HandleRebindStart;
			_rebindService.OnRebindFinished += HandleRebindFinish;
			_rebindButton.onClick.AddListener(OnRebindButtonClicked);

			UpdateKeyText(model.Value);
		}

		public void Unbind()
		{
			if (_model == null)
				return;

			_model.OnValueChanged -= UpdateKeyText;
			_rebindService.OnRebindStarted -= HandleRebindStart;
			_rebindService.OnRebindFinished -= HandleRebindFinish;
			_rebindButton.onClick.RemoveListener(OnRebindButtonClicked);
			_model = null;
		}

		private void OnRebindButtonClicked()
		{
			_rebindService.StartRebinding(_model.Key);
		}

		private void HandleRebindStart(string actionKey)
		{
			if (_model != null && _model.Key == actionKey)
			{
				_keyText.text = WaitingForInputText;
			}
		}

		private void HandleRebindFinish(string actionKey, KeyCode newKey)
		{
			if (_model != null && _model.Key == actionKey)
			{
				_model.SetValue(newKey);

				UpdateKeyText(newKey);
			}
		}

		private void UpdateKeyText(KeyCode newKey)
		{
			_keyText.text = newKey.ToString();
		}
	}
}
