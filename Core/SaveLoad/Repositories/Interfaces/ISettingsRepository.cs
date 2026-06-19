using System.Collections.Generic;

namespace EFK2.Core.SaveLoad.Repositories.Interfaces
{
	public interface ISettingsRepository
	{
		T Load<T>(string key, T defaultValue);
		void SaveSettings(IReadOnlyDictionary<string, object> settingsData);
		void DeleteKeys(IReadOnlyCollection<string> keys);
	}
}
