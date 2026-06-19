using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Builder.Interfaces;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Data.Models;
using EFK2.Features.Dialogs.Provider.Interfaces;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.Dialogs.Builder
{
	public sealed class DialogModelBuilder : IDialogModelBuilder, ILateDisposable
	{
		private readonly Dictionary<string, SpeakerModel> _loadedSpeakersCache = new();

		private readonly ISpeakerLoader _speakerLoader;
		private readonly ISpeakerSpriteLoader _speakerSpriteLoader;

		[Inject]
		public DialogModelBuilder(ISpeakerLoader speakerLoader, ISpeakerSpriteLoader speakerSpriteLoader)
		{
			_speakerLoader = speakerLoader;
			_speakerSpriteLoader = speakerSpriteLoader;
		}

		public async UniTask<DialogSceneModel> BuildModelAsync(DialogScene sceneAsset)
		{
			var sentenceModels = new List<SentenceModel>();

			List<Sentence> sentences = sceneAsset.Sentences;

			for (int i = 0; i < sentences.Count; i++)
			{
				var sentenceData = sentences[i];
				var speakerRef = sentenceData.SpeakerReference;

				if (_loadedSpeakersCache.TryGetValue(speakerRef.AssetGUID, out var speakerModel) == false)
				{
					var speakerAsset = await _speakerLoader.LoadSpeakerAsync(speakerRef);

					if (speakerAsset == null)
						continue;

					var speakerSprite = await _speakerSpriteLoader.LoadSpriteAsync(speakerAsset.SpeakerSpriteReference);

					speakerModel = new SpeakerModel(speakerAsset.SpeakerName, speakerSprite, speakerAsset.TextColor);

					_loadedSpeakersCache[speakerRef.AssetGUID] = speakerModel;
				}

				var sentenceModel = new SentenceModel(sentenceData.Text, speakerModel, sentenceData.SentenceActions, sentenceData.SentenceClipReference);

				sentenceModels.Add(sentenceModel);
			}

			return new DialogSceneModel(sentenceModels, sceneAsset.BackgroundSpriteReference, sceneAsset.BackgroundMusicReference, sceneAsset.NextDialogDefinition);
		}

		public void LateDispose()
		{
			_loadedSpeakersCache.Clear();
		}
	}
}
