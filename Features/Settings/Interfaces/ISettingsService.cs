using System;
using System.Collections.Generic;

namespace EFK2.Features.Settings.Interfaces
{
	public interface ISettingsService
	{
		bool HasUnsavedChanges { get; }
		event Action<bool> UnsavedChangesStateChange;
		IReadOnlyCollection<ISettingModel> GetAllSettings();
		void ApplyAllChangedSettings();
		void RevertAllUnsavedChanges();
		void ResetAllSettings();
	}
}