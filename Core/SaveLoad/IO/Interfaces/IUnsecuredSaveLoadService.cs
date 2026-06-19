namespace EFK2.Core.SaveLoad.IO.Interfaces
{
	public interface IUnsecuredSaveLoadService
	{
		T Load<T>(string key, T defaultValue, string filePath);
		void Save<T>(string key, T value, string filePath);
		void Delete(string key, string filePath);
	}
}
