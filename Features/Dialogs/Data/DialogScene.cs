using EFK2.Features.Dialogs.Data.Character;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Data
{
	[CreateAssetMenu(fileName = "NewDialogScene", menuName = "Game/Dialogs/Dialog Scene", order = 58)]
	public class DialogScene : ScriptableObject
	{
		[Header("Sentences")]
		[SerializeField] private List<Sentence> _sentences;

		[Header("NextScene")]
		[SerializeField] private DialogDefinition _nextDialogDefinition;

		[Header("Resources")]
		[SerializeField] private AssetReferenceSprite _backgroundSpriteReference;
		[SerializeField] private AssetReferenceT<AudioClip> _backgroundMusicReference;

		public List<Sentence> Sentences => _sentences;
		public DialogDefinition NextDialogDefinition => _nextDialogDefinition;
		public AssetReferenceSprite BackgroundSpriteReference => _backgroundSpriteReference;
		public AssetReferenceT<AudioClip> BackgroundMusicReference => _backgroundMusicReference;
	}

	[Serializable]
	public sealed class Sentence
	{
		[SerializeField] private string _text;
		[SerializeField] private AssetReferenceT<Speaker> _speakerReference;
		[SerializeField] private List<SentenceActions> _sentenceActions;
		[SerializeField] private AssetReferenceT<AudioClip> _sentenceClipReference;

		public string Text => _text;
		public AssetReferenceT<Speaker> SpeakerReference => _speakerReference;
		public List<SentenceActions> SentenceActions => _sentenceActions;
		public AssetReferenceT<AudioClip> SentenceClipReference => _sentenceClipReference;
	}

	[Serializable]
	public sealed class SentenceActions
	{
		[SerializeField] private DialogActions _dialogActions;
		[SerializeField] private float _duration;

		public DialogActions DialogAction => _dialogActions;
		public float Duration => _duration;
	}
}