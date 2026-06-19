using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Settings.Interfaces;
using EFK2.Features.Settings.Models;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.Settings.Factories
{
	public sealed class GameSettingsFactory : ISettingModelFactory
	{
		private readonly ILocalizationService _localizationService;

		private const int LanguageDefaultValue = 1;

		[Inject]
		public GameSettingsFactory(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
		}

		public IEnumerable<ISettingModel> CreateModels()
		{
			yield return new LanguageSettingModel(SettingsKeys.LanguageKey, _localizationService, LanguageDefaultValue);
		}
	}
}
