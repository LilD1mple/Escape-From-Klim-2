using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ZLinq;

namespace EFK2.Core.Localization
{
	[CreateAssetMenu(fileName = "NewLocalizationDefinition", menuName = "Game/Localization/Localization Definition")]
	public class LocalizationDefinition : ScriptableObject
	{
		[SerializeField] private List<LanguageLocalizationMapping> _languageLocalizationMappings;

		public AssetReferenceT<LocalizationTable> GetLocalizationByLanguage(Language language)
		{
			return _languageLocalizationMappings
				.AsValueEnumerable()
				.FirstOrDefault(l => l.Language == language)
				?.LocalizationReference;
		}
	}

	[Serializable]
	public sealed class LanguageLocalizationMapping
	{
		[SerializeField] private Language _language;
		[SerializeField] private AssetReferenceT<LocalizationTable> _localizationReference;

		public Language Language => _language;
		public AssetReferenceT<LocalizationTable> LocalizationReference => _localizationReference;
	}
}
