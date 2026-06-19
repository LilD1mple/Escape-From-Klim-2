using EFK2.Core.SaveLoad.IO.Interfaces;
using System;
using System.Collections.Generic;

namespace EFK2.Core.SaveLoad.Repositories
{
	public abstract class KeyValidatorRepository : BaseRepository
	{
		protected KeyValidatorRepository(ISecuredSaveLoadService saveLoadService) : base(saveLoadService) { }

		protected new abstract HashSet<string> KnownKeys { get; }

		protected virtual T LoadAndValidate<T>(string key, T defaultValue, string fileName)
		{
			if (KnownKeys.Contains(key) == false)
				throw new ArgumentException($"Попытка загрузить данные по неизвестному ключу: {key} в репозитории {GetType().Name}");

			return LoadInternal(key, defaultValue, fileName);
		}

		protected virtual void SaveAndValidate<T>(string key, T value, string fileName)
		{
			if (KnownKeys.Contains(key) == false)
				throw new ArgumentException($"Попытка сохранить данные по неизвестному ключу: {key} в репозитории {GetType().Name}");

			SaveInternal(key, value, fileName);
		}

		protected virtual void DeleteAndValidate(string key, string fileName)
		{
			if (KnownKeys.Contains(key) == false)
				throw new ArgumentException($"Попытка удалить данные по неизвестному ключу: {key} в репозитории {GetType().Name}");

			DeleteInternal(key, fileName);
		}
	}
}
