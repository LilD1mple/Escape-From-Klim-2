using EFK2.Core.SaveLoad.IO.Interfaces;
using EFK2.Features.UI.Notifications.Interfaces;
using System;
using System.Security;
using System.Security.Cryptography;
using UnityEngine;
using Zenject;

namespace EFK2.Core.SaveLoad.IO
{
	public sealed class EasySaveLoadService : ISecuredSaveLoadService, IUnsecuredSaveLoadService
	{
		private readonly ES3Settings _settings;
		private readonly INotificationService _notificationService;

		private const string CorruptedFileNotificationKey = "SaveDataCorrupted";

		[Inject]
		public EasySaveLoadService(INotificationService notificationService, ES3Settings settings)
		{
			_notificationService = notificationService;
			_settings = settings;
		}

		T ISecuredSaveLoadService.Load<T>(string key, T defaultValue, string filePath)
		{
			return Load(key, defaultValue, filePath, true);
		}

		T IUnsecuredSaveLoadService.Load<T>(string key, T defaultValue, string filePath)
		{
			return Load(key, defaultValue, filePath, false);
		}

		void ISecuredSaveLoadService.Save<T>(string key, T value, string filePath)
		{
			Save(key, value, filePath, true);
		}

		void IUnsecuredSaveLoadService.Save<T>(string key, T value, string filePath)
		{
			Save(key, value, filePath, false);
		}

		void ISecuredSaveLoadService.Delete(string key, string filePath)
		{
			Delete(key, filePath, true);
		}

		void IUnsecuredSaveLoadService.Delete(string key, string filePath)
		{
			Delete(key, filePath, false);
		}

		private T Load<T>(string key, T defaultValue, string filePath, bool useSettings)
		{
			try
			{
				if (ES3.KeyExists(key, filePath, useSettings ? _settings : null) == false)
				{
					return defaultValue;
				}

				return ES3.Load(key, filePath, defaultValue, useSettings ? _settings : null);
			}
			catch (Exception ex)
			{
				if (ex is FormatException || ex is SecurityException || ex is CryptographicException)
				{
					HandleCorruptedFile("Данные были изменены или повреждены. Они больше не являются действительными.", filePath, ex);
					return defaultValue;
				}

				HandleCorruptedFile("Произошла непредвиденная ошибка при загрузке данных.", filePath, ex);
				return defaultValue;
			}
		}

		private void Save<T>(string key, T value, string filePath, bool useSettings)
		{
			try
			{
				ES3.Save(key, value, filePath, useSettings ? _settings : null);
			}
			catch (Exception ex)
			{
				HandleCorruptedFile("Не удалось сохранить данные.", filePath, ex);
			}
		}

		private void Delete(string key, string filePath, bool useSettings)
		{
			ES3.DeleteKey(key, filePath, useSettings ? _settings : null);
		}

		private void HandleCorruptedFile(string internalMessage, string filePath, Exception ex)
		{
			Debug.LogError($"[{nameof(EasySaveLoadService)}] Ошибка чтения файла '{filePath}'. {internalMessage}\n{ex.Message}");

			if (ES3.FileExists(filePath))
			{
				ES3.DeleteFile(filePath, _settings);
				Debug.LogWarning($"[{nameof(EasySaveLoadService)}] Поврежденный файл '{filePath}' был удален.");
			}

			_notificationService.AddNotification(CorruptedFileNotificationKey);
		}
	}
}
