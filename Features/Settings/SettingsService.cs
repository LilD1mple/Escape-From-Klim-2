using EFK2.Core.SaveLoad.Repositories.Interfaces;
using EFK2.Features.Settings.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using ZLinq;

namespace EFK2.Features.Settings
{
	public sealed class SettingsService : ISettingsService, IRegisterSettingModelService, IDisposable
	{
		private readonly ISettingsRepository _settingsRepository;

		private readonly Dictionary<string, ISettingModel> _allSettings = new();

		public event Action<bool> UnsavedChangesStateChange;

		[Inject]
		public SettingsService(ISettingsRepository settingsRepository)
		{
			_settingsRepository = settingsRepository;
		}

		public bool HasUnsavedChanges { get; private set; } = false;

		public IReadOnlyCollection<ISettingModel> GetAllSettings()
		{
			return _allSettings.Values;
		}

		public void ApplyAllChangedSettings()
		{
			var dirtySettingsData = new Dictionary<string, object>();

			foreach (var setting in _allSettings.Values.Where(s => s.IsDirty))
			{
				setting.Apply();

				if (setting is ISettingModel<float> fm) dirtySettingsData[setting.Key] = fm.Value;
				else if (setting is ISettingModel<int> im) dirtySettingsData[setting.Key] = im.Value;
				else if (setting is ISettingModel<bool> bm) dirtySettingsData[setting.Key] = bm.Value;
				else if (setting is ISettingModel<KeyCode> km) dirtySettingsData[setting.Key] = km.Value;
			}

			if (dirtySettingsData.Any())
			{
				_settingsRepository.SaveSettings(dirtySettingsData);
			}

			UpdateDirtyState();
		}

		public void RevertAllUnsavedChanges()
		{
			foreach (var setting in _allSettings.Values)
			{
				setting.RevertChanges();
			}

			UpdateDirtyState();
		}

		public void ResetAllSettings()
		{
			_settingsRepository.DeleteKeys(_allSettings.Keys);

			foreach (var setting in _allSettings.Values)
			{
				setting.ResetToDefault();
			}

			UpdateDirtyState();
		}

		public void RegisterModel(ISettingModel settingModel)
		{
			if (settingModel == null || _allSettings.ContainsKey(settingModel.Key))
				return;

			LoadValueToModel(settingModel);

			_allSettings[settingModel.Key] = settingModel;

			if (settingModel is ISettingModel<float> floatModel) floatModel.OnValueChanged += _ => UpdateDirtyState();
			if (settingModel is ISettingModel<int> intModel) intModel.OnValueChanged += _ => UpdateDirtyState();
			if (settingModel is ISettingModel<bool> boolModel) boolModel.OnValueChanged += _ => UpdateDirtyState();
			if (settingModel is ISettingModel<KeyCode> keyCodeModel) keyCodeModel.OnValueChanged += _ => UpdateDirtyState();
		}

		public void Dispose()
		{
			UnsubscribeFromEvents();

			_allSettings.Clear();
		}

		private void UnsubscribeFromEvents()
		{
			foreach (var setting in _allSettings.Values)
			{
				if (setting is ISettingModel<float> floatModel) floatModel.OnValueChanged -= _ => HandleSettingChanged();
				if (setting is ISettingModel<int> intModel) intModel.OnValueChanged -= _ => HandleSettingChanged();
				if (setting is ISettingModel<bool> boolModel) boolModel.OnValueChanged -= _ => HandleSettingChanged();
				if (setting is ISettingModel<KeyCode> keyCodeModel) keyCodeModel.OnValueChanged -= _ => HandleSettingChanged();
			}
		}

		private void HandleSettingChanged()
		{
			UpdateDirtyState();
		}

		private void LoadValueToModel(ISettingModel settingModel)
		{
			var loadedValue = _settingsRepository.Load<object>(settingModel.Key, null);

			if (settingModel is ISettingModel<float> fm) fm.SetupWithValue(loadedValue);
			else if (settingModel is ISettingModel<int> im) im.SetupWithValue(loadedValue);
			else if (settingModel is ISettingModel<bool> bm) bm.SetupWithValue(loadedValue);
			else if (settingModel is ISettingModel<KeyCode> km) km.SetupWithValue(loadedValue);
		}

		private void UpdateDirtyState()
		{
			HasUnsavedChanges = _allSettings.Values.AsValueEnumerable().Any(s => s.IsDirty);

			UnsavedChangesStateChange?.Invoke(HasUnsavedChanges);
		}
	}
}
