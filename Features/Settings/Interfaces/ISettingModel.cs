using System;

namespace EFK2.Features.Settings.Interfaces
{
	public interface ISettingModel
	{
		string Key { get; }
		bool IsDirty { get; }
		event Action OnApplied;

		void Apply();
		void ResetToDefault();
		void RevertChanges();
	}

	public interface ISettingModel<T> : ISettingModel
	{
		T Value { get; }
		T DefaultValue { get; }
		event Action<T> OnValueChanged;

		void SetValue(T newValue);
		void SetupWithValue(object loadedValue);
	}
}
