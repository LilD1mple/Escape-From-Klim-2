using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Data.Models
{
	public sealed class SentenceModel
	{
		public SentenceModel(string text, SpeakerModel speaker, IReadOnlyList<SentenceActions> actions, AssetReferenceT<AudioClip> audioClipRef)
		{
			Text = text;
			Speaker = speaker;
			Actions = actions;
			AudioClipReference = audioClipRef;
		}

		public string Text { get; }
		public SpeakerModel Speaker { get; }
		public IReadOnlyList<SentenceActions> Actions { get; }
		public AssetReferenceT<AudioClip> AudioClipReference { get; }
	}
}
