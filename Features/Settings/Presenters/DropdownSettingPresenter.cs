using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Settings.Interfaces;
using Michsky.UI.Dark;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using ZLinq;

namespace EFK2.Features.Settings.Presenters
{
	public class DropdownSettingPresenter : MonoBehaviour, ISettingPresenter<int>, IEventReceiver<LanguageChangedSignal>
	{
		[Header("Source")]
		[SerializeField] private TMP_Dropdown _standardDropdown;
		[SerializeField] private CustomDropdown _customDropdown;
		[SerializeField] private List<Option> _optionsData;

		[Header("Key")]
		[SerializeField, SettingsKeys] private string _key;

		private ISettingModel<int> _model;

		private EventBus _eventBus;

		private ILocalizationService _localizationService;

		private readonly UniqueId _uniqueId = new();

		private UnityAction<int> _valueChangeListener;

		public string SettingKey => _key;
		public bool IsBound => _model != null;
		public UniqueId Id => _uniqueId;

		private int DropdownValue
		{
			get => _standardDropdown != null ? _standardDropdown.value : _customDropdown.value;
			set
			{
				if (_standardDropdown != null) _standardDropdown.value = value;
				if (_customDropdown != null) _customDropdown.value = value;
			}
		}

		[Inject]
		public void Construct(ILocalizationService localizationService, EventBus eventBus)
		{
			_localizationService = localizationService;
			_eventBus = eventBus;
		}

		public void Bind(ISettingModel<int> model)
		{
			_model = model;
			_model.OnValueChanged += UpdateDropdownValue;
			_eventBus.Subscribe(this);

			_valueChangeListener = OnDropdownValueChanged;
			if (_standardDropdown != null) _standardDropdown.onValueChanged.AddListener(_valueChangeListener);
			if (_customDropdown != null) _customDropdown.onValueChanged.AddListener(_valueChangeListener);

			RebuildDropdownOptions();
		}

		public void Unbind()
		{
			if (_model == null)
				return;

			_model.OnValueChanged -= UpdateDropdownValue;
			_eventBus.Unsubscribe(this);
			if (_standardDropdown != null) _standardDropdown.onValueChanged.RemoveListener(_valueChangeListener);
			if (_customDropdown != null) _customDropdown.onValueChanged.RemoveListener(_valueChangeListener);
			_model = null;
		}

		public void OnEvent(LanguageChangedSignal @event)
		{
			RebuildDropdownOptions();
		}

		private void OnDropdownValueChanged(int uiIndex)
		{
			_model.SetValue(uiIndex);
		}

		private void UpdateDropdownValue(int modelIndex)
		{
			if (_standardDropdown != null) _standardDropdown.onValueChanged.RemoveListener(_valueChangeListener);
			if (_customDropdown != null) _customDropdown.onValueChanged.RemoveListener(_valueChangeListener);

			DropdownValue = modelIndex;

			if (_standardDropdown != null) _standardDropdown.RefreshShownValue();
			if (_customDropdown != null) _customDropdown.RefreshShownValue();

			if (_standardDropdown != null) _standardDropdown.onValueChanged.AddListener(_valueChangeListener);
			if (_customDropdown != null) _customDropdown.onValueChanged.AddListener(_valueChangeListener);
		}

		private void RebuildDropdownOptions()
		{
			if (_standardDropdown != null) _standardDropdown.ClearOptions();
			if (_customDropdown != null) _customDropdown.ClearOptions();

			if (_optionsData == null)
				return;

			var localizedOptions = _optionsData
				.AsValueEnumerable()
				.Select(option => _localizationService.GetLocalizedValue(option.LocalizationKey))
				.ToList();

			if (_standardDropdown != null) _standardDropdown.AddOptions(localizedOptions);
			if (_customDropdown != null) _customDropdown.AddOptions(localizedOptions);

			UpdateDropdownValue(_model.Value);
		}
	}

	[Serializable]
	public sealed class Option
	{
		[SerializeField] private string _localizationKey;

		public string LocalizationKey => _localizationKey;
	}
}
