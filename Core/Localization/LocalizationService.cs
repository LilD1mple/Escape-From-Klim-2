using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Signals;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Core.Localization.Interfaces;
using EFK2.Core.Localization.Provider.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Core.Localization
{
	public sealed class LocalizationService : ILocalizationService, IAsyncInitializable, IDisposable
	{
		private LocalizationTable _currentTable;

		private readonly Dictionary<int, Language> _languages = new()
		{
			{ 0, Language.RU },
			{ 1, Language.EN },
		};

		private readonly LocalizationDefinition _localizationDefinition;

		private readonly EventBus _eventBus;

		private readonly ILocalizationTableLoader _localizationTableLoader;
		private readonly ILocalizationTableReleaser _localizationTableReleaser;

		[Inject]
		public LocalizationService(
			ILocalizationTableLoader loader, ILocalizationTableReleaser localizationTableReleaser, EventBus eventBus,
			LocalizationDefinition localizationDefinition)
		{
			_localizationTableLoader = loader;
			_localizationTableReleaser = localizationTableReleaser;
			_eventBus = eventBus;
			_localizationDefinition = localizationDefinition;
		}

		public Language CurrentLanguage { get; private set; }

		public async UniTask InitializeAsync()
		{
			await LoadInitialLanguageAsync();
		}

		public void SetLanguage(int languageIndex)
		{
			if (_languages.TryGetValue(languageIndex, out Language language) == false || CurrentLanguage == language || _currentTable == null)
				return;

			LoadLocalizationAsync(language).Forget();
		}

		public string GetLocalizedValue(string key)
		{
			if (_currentTable == null)
			{
				Debug.LogError($"[{nameof(LocalizationService)}] Не найдена таблица ключей для текущего языка.");
				return $"[Table for {CurrentLanguage} not loaded]";
			}

			string value = _currentTable.GetValue(key);

			return string.IsNullOrEmpty(value) ? $"[{key}]" : value;
		}

		public void Dispose()
		{
			if (_currentTable != null)
			{
				_localizationTableReleaser.ReleaseCurrentTable();
				_currentTable = null;
			}
		}

		private async UniTask LoadInitialLanguageAsync()
		{
			Language languageToLoad = GetSystemLanguage();

			await LoadLocalizationAsync(languageToLoad);
		}

		private async UniTask LoadLocalizationAsync(Language language)
		{
			CurrentLanguage = language;

			AssetReferenceT<LocalizationTable> localizationReference = _localizationDefinition.GetLocalizationByLanguage(language);

			_currentTable = await _localizationTableLoader.LoadTableAsync(localizationReference);

			_eventBus.Raise(new LanguageChangedSignal());
		}

		private Language GetSystemLanguage() => Application.systemLanguage switch
		{
			SystemLanguage.Russian or SystemLanguage.Belarusian or SystemLanguage.Ukrainian => Language.RU,
			_ => Language.EN,
		};
	}
}
