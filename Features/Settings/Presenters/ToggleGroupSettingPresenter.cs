using EFK2.Features.Settings.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EFK2.Features.Settings.Presenters
{
	public class ToggleGroupSettingPresenter : MonoBehaviour, ISettingPresenter<int>
	{
		[Header("UI")]
		[SerializeField] private List<Toggle> _toggles;

		[Header("Key")]
		[SerializeField, SettingsKeys] private string _key;

		private ISettingModel<int> _model;

		public string SettingKey => _key;
		public bool IsBound => _model != null;

		public void Bind(ISettingModel<int> model)
		{
			_model = model;

			_model.OnValueChanged += UpdateTogglesState;

			for (int i = 0; i < _toggles.Count; i++)
			{
				int index = i;
				_toggles[i].onValueChanged.AddListener(isOn =>
				{
					if (isOn)
					{
						OnToggleSelected(index);
					}
				});
			}

			UpdateTogglesState(model.Value);
		}

		public void Unbind()
		{
			if (_model == null)
				return;

			_model.OnValueChanged -= UpdateTogglesState;

			for (int i = 0; i < _toggles.Count; i++)
			{
				int index = i;
				_toggles[i].onValueChanged.RemoveListener(isOn =>
				{
					if (isOn)
					{
						OnToggleSelected(index);
					}
				});
			}

			_model = null;
		}

		private void OnToggleSelected(int index)
		{
			_model.SetValue(index);
		}

		private void UpdateTogglesState(int modelIndex)
		{
			if (modelIndex < 0 || modelIndex >= _toggles.Count)
				return;

			_toggles[modelIndex].isOn = true;
		}
	}
}
