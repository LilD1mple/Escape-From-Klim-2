using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Features.Dialogs.Actions.Interfaces;
using EFK2.Features.Dialogs.Audio.Interfaces;
using EFK2.Features.Dialogs.Data.Models;
using EFK2.Features.Dialogs.Provider.Interfaces;
using EFK2.Features.Dialogs.Scenes.Player.Interfaces;
using EFK2.Features.Dialogs.Text.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using System;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Dialogs.Scenes.Player
{
	public sealed class DialogScenePlayer : IDialogScenePlayer, IPauseable, IInitializable, IDisposable
	{
		private readonly PauseService _pauseService;

		private readonly ITextAnimatorService _textAnimator;
		private readonly IDialogAudioService _audioService;
		private readonly ISentenceActionsHandler _sentenceActionsHandler;
		private readonly IDialogAudioLoader _audioLoader;

		[Inject]
		public DialogScenePlayer(
			ITextAnimatorService textAnimatorService, IDialogAudioService dialogAudioService,
			IDialogAudioLoader dialogAudioLoader, ISentenceActionsHandler sentenceActionsHandler, PauseService pauseService)
		{
			_textAnimator = textAnimatorService;
			_audioService = dialogAudioService;
			_audioLoader = dialogAudioLoader;
			_sentenceActionsHandler = sentenceActionsHandler;
			_pauseService = pauseService;
		}

		public bool IsPlaying => _textAnimator.IsPlaying;

		public void Initialize()
		{
			_pauseService.Register(this);
		}

		public void Dispose()
		{
			_pauseService.Unregister(this);
		}

		public void PlaySentence(SentenceModel sentence)
		{
			PlaySentenceAsync(sentence).Forget();
		}

		public void BreakCurrentSentence()
		{
			_audioService.StopClip();
			_textAnimator.BreakAnimation();
		}

		public void CompleteTextAnimation()
		{
			_textAnimator.CompleteTextAnimation();
		}

		public void SetPause(bool isPaused)
		{
			isPaused.CompareByTernaryOperation(_audioService.Pause, _audioService.UnPause);

			_textAnimator.SetPause(isPaused);
		}

		private async UniTaskVoid PlaySentenceAsync(SentenceModel sentence)
		{
			PrepareSentence();

			_sentenceActionsHandler.HandleActions(sentence);

			AudioClip clip = await _audioLoader.LoadClipAsync(sentence.AudioClipReference);

			if (clip != null)
			{
				_audioService.PlayClip(clip);
			}

			_textAnimator.AnimateSentence(sentence);
		}

		private void PrepareSentence()
		{
			_audioService.StopClip();
			_textAnimator.ClearText();
		}
	}
}