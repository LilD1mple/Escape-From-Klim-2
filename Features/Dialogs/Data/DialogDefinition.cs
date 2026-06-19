using EFK2.Core.Localization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ZLinq;

namespace EFK2.Features.Dialogs.Data
{
	[CreateAssetMenu(fileName = "NewDialogDefinition", menuName = "Game/Dialogs/Dialog Definition")]
	public class DialogDefinition : ScriptableObject
	{
		[SerializeField] private AssetReferenceT<DialogScene> _fallbackScene;

		[SerializeField] private List<LanguageMapping> _languageMappings;

		public AssetReferenceT<DialogScene> GetReferenceForLanguage(Language language)
		{
			var mapping = _languageMappings.AsValueEnumerable().FirstOrDefault(m => m.Language == language);

			return mapping != null && mapping.SceneReference.RuntimeKeyIsValid() ? mapping.SceneReference : _fallbackScene;
		}
	}

	[Serializable]
	public sealed class LanguageMapping
	{
		[SerializeField] private Language _language;
		[SerializeField] private AssetReferenceT<DialogScene> _sceneReference;

		public Language Language => _language;
		public AssetReferenceT<DialogScene> SceneReference => _sceneReference;
	}
}
