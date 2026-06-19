using Cysharp.Threading.Tasks;
using EFK2.Features.Audio.Music.Interfaces;
using EFK2.Features.Dialogs.Builder.Interfaces;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Data.Models;
using EFK2.Features.Dialogs.Provider.Interfaces;
using EFK2.Features.Dialogs.Scenes.Background.Interfaces;
using EFK2.Features.Dialogs.Scenes.Orchestrator.Interfaces;
using EFK2.Features.Dialogs.Scenes.Player.Interfaces;
using EFK2.Features.Dialogs.Scenes.Preloader.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Dialogs.Scenes.Orchestrator
{
	public sealed class DialogFlowOrchestrator : IDialogFlowOrchestrator
	{
		private bool _isTransitioning = false;
		private int _sentenceIndex = -1;

		private DialogDefinition _currentDialogDefinition;
		private DialogSceneModel _currentSceneModel;

		private readonly IDialogSceneLoader _sceneLoader;
		private readonly IDialogModelBuilder _modelBuilder;
		private readonly IDialogScenePlayer _scenePlayer;
		private readonly IDialogAssetPreloader _assetPreloader;
		private readonly IBackgroundViewer _backgroundViewer;
		private readonly IMusicPlayer _musicPlayer;
		private readonly IDialogAudioLoader _audioLoader;
		private readonly IBackgroundSpriteLoader _backgroundSpriteLoader;

		public event Action OnSequenceFinished;

		[Inject]
		public DialogFlowOrchestrator(
			IDialogSceneLoader sceneLoader, IDialogModelBuilder modelBuilder, IDialogScenePlayer scenePlayer,
			IDialogAssetPreloader assetPreloader, IBackgroundViewer backgroundViewer, IMusicPlayer musicPlayer,
			IDialogAudioLoader audioLoader, IBackgroundSpriteLoader backgroundSpriteLoader)
		{
			_sceneLoader = sceneLoader;
			_modelBuilder = modelBuilder;
			_scenePlayer = scenePlayer;
			_assetPreloader = assetPreloader;
			_backgroundViewer = backgroundViewer;
			_musicPlayer = musicPlayer;
			_audioLoader = audioLoader;
			_backgroundSpriteLoader = backgroundSpriteLoader;
			_backgroundViewer = backgroundViewer;
			_musicPlayer = musicPlayer;
			_audioLoader = audioLoader;
		}

		public void StartSequence(DialogDefinition startDefinition)
		{
			TransitionToSceneAsync(startDefinition, 0).Forget();
		}

		public void SkipSequence()
		{
			_scenePlayer.BreakCurrentSentence();
		}

		public void Advance()
		{
			if (_isTransitioning)
				return;

			if (_scenePlayer.IsPlaying)
			{
				_scenePlayer.CompleteTextAnimation();
				return;
			}

			if (_currentSceneModel == null)
				return;

			if (_sentenceIndex + 1 >= _currentSceneModel.Sentences.Count)
			{
				var nextDefinition = _currentSceneModel.NextDialogDefinition;
				if (nextDefinition != null)
				{
					TransitionToSceneAsync(nextDefinition, 0).Forget();
				}
				else
				{
					OnSequenceFinished?.Invoke();
				}
			}
			else
			{
				_sentenceIndex++;
				_assetPreloader.NotifySentenceWillPlay(_currentSceneModel, _sentenceIndex);
				_scenePlayer.PlaySentence(_currentSceneModel.Sentences[_sentenceIndex]);
			}
		}

		public async UniTask ReloadCurrentSceneAsync()
		{
			if (_isTransitioning || _currentDialogDefinition == null)
				return;

			await TransitionToSceneAsync(_currentDialogDefinition, _sentenceIndex);
		}

		private async UniTask TransitionToSceneAsync(DialogDefinition definition, int sentenceIndexToStart)
		{
			if (_isTransitioning)
				return;

			try
			{
				_isTransitioning = true;
				_assetPreloader.ClearAll();
				_currentDialogDefinition = definition;

				var sceneAsset = await _sceneLoader.LoadDialogSceneAsync(definition);
				if (sceneAsset == null)
				{
					OnSequenceFinished?.Invoke();
					return;
				}

				_currentSceneModel = await _modelBuilder.BuildModelAsync(sceneAsset);
				await PrepareSceneVisualsAsync(_currentSceneModel);

				_sentenceIndex = sentenceIndexToStart;
				if (_sentenceIndex >= 0 && _sentenceIndex < _currentSceneModel.Sentences.Count)
				{
					_assetPreloader.NotifySentenceWillPlay(_currentSceneModel, _sentenceIndex);
					_scenePlayer.PlaySentence(_currentSceneModel.Sentences[_sentenceIndex]);
				}
				else if (_currentSceneModel.Sentences.Count > 0)
				{
					_sentenceIndex = 0;
					_assetPreloader.NotifySentenceWillPlay(_currentSceneModel, _sentenceIndex);
					_scenePlayer.PlaySentence(_currentSceneModel.Sentences[0]);
				}
			}
			finally
			{
				_isTransitioning = false;
			}
		}


		private async UniTask PrepareSceneVisualsAsync(DialogSceneModel sceneModel)
		{
			var backgroundTask = LoadDialogBackgroundAsync(sceneModel.BackgroundReference);
			var musicTask = LoadBackgroundMusicAsync(sceneModel.MusicReference);

			await UniTask.WhenAll(backgroundTask, musicTask);
		}

		private async UniTask LoadDialogBackgroundAsync(AssetReferenceSprite backgroundReference)
		{
			Sprite background = await _backgroundSpriteLoader.LoadBackgroundSpriteAsync(backgroundReference);

			if (background != null)
			{
				_backgroundViewer.SetBackground(background, 2f);
			}
		}

		private async UniTask LoadBackgroundMusicAsync(AssetReferenceT<AudioClip> musicReference)
		{
			AudioClip music = await _audioLoader.LoadClipAsync(musicReference);

			if (music != null)
			{
				_musicPlayer.PlaySingleTrack(music);
			}
		}
	}
}
