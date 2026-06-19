using EFK2.Core.SaveLoad.IO.Interfaces;
using System.Collections.Generic;

namespace EFK2.Core.SaveLoad.Repositories
{
	public abstract class BaseRepository
	{
		private readonly ISecuredSaveLoadService _saveLoadService;

		protected BaseRepository(ISecuredSaveLoadService saveLoadService)
		{
			_saveLoadService = saveLoadService;
		}

		protected virtual HashSet<string> KnownKeys { get; }

		protected virtual T LoadInternal<T>(string key, T defaultValue, string fileName)
		{
			return _saveLoadService.Load(key, defaultValue, fileName);
		}

		protected virtual void SaveInternal<T>(string key, T value, string fileName)
		{
			_saveLoadService.Save(key, value, fileName);
		}

		protected virtual void DeleteInternal(string key, string fileName)
		{
			_saveLoadService.Delete(key, fileName);
		}
	}
}
