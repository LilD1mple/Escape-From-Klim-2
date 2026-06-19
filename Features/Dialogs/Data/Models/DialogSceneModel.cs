using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Data.Models
{
	public sealed class DialogSceneModel
	{
		public DialogSceneModel(IReadOnlyList<SentenceModel> sentences, AssetReferenceSprite backgroundReference, AssetReferenceT<AudioClip> musicReference, DialogDefinition nextDefinition)
		{
			Sentences = sentences;
			BackgroundReference = backgroundReference;
			MusicReference = musicReference;
			NextDialogDefinition = nextDefinition;
		}

		public IReadOnlyList<SentenceModel> Sentences { get; }
		public DialogDefinition NextDialogDefinition { get; }
		public AssetReferenceT<AudioClip> MusicReference { get; }
		public AssetReferenceSprite BackgroundReference { get; }
	}
}
