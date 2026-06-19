using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Data.Models;
using EFK2.Features.Dialogs.Text.Interfaces;
using System;
using System.Threading;
using TMPro;
using UnityEngine;

namespace EFK2.Features.Dialogs.Text
{
	public sealed class DialogTextAnimatorService : ITextAnimatorService
	{
		private bool _isPlaying = false;
		private bool _isPaused = false;

		private CancellationTokenSource _typewriterCancellationToken;

		private readonly TMP_Text _personNameText;
		private readonly TMP_Text _personPhraseText;

		private readonly float _writeDelay;

		public bool IsPlaying => _isPlaying;

		public DialogTextAnimatorService(TMP_Text personNameText, TMP_Text personPhraseText, float writeDelay)
		{
			_personNameText = personNameText;
			_personPhraseText = personPhraseText;
			_writeDelay = writeDelay;
		}

		public void AnimateSentence(SentenceModel sentence)
		{
			BreakAnimation();

			FillSentence(sentence);

			_typewriterCancellationToken = new CancellationTokenSource();
			AnimateTextPro(sentence.Text, _typewriterCancellationToken.Token).Forget();
		}

		public void BreakAnimation()
		{
			if (_isPlaying)
			{
				CancelToken();
			}
			else
			{
				ClearText();
			}
		}

		public void ClearText()
		{
			CancelToken();

			_personNameText.text = string.Empty;
			_personPhraseText.text = string.Empty;
		}

		public void CompleteTextAnimation()
		{
			if (_isPlaying)
			{
				CancelToken();
			}
		}

		public void SetPause(bool isPaused)
		{
			_isPaused = isPaused;
		}

		private void FillSentence(SentenceModel sentence)
		{
			_personNameText.text = sentence.Speaker.Name;

			_personNameText.color = sentence.Speaker.Color;
		}

		private async UniTaskVoid AnimateTextPro(string text, CancellationToken token)
		{
			_isPlaying = true;

			_personPhraseText.text = text;
			_personPhraseText.ForceMeshUpdate();

			TMP_TextInfo textInfo = _personPhraseText.textInfo;
			int characterCount = textInfo.characterCount;

			Color32[] vertexColors = textInfo.meshInfo[0].colors32;
			for (int i = 0; i < characterCount; i++)
			{
				var charInfo = textInfo.characterInfo[i];

				if (charInfo.isVisible == false)
					continue;

				for (int j = 0; j < 4; j++)
				{
					vertexColors[charInfo.vertexIndex + j].a = 0;
				}
			}
			_personPhraseText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

			try
			{
				for (int i = 0; i < characterCount; i++)
				{
					token.ThrowIfCancellationRequested();

					var charInfo = textInfo.characterInfo[i];

					if (charInfo.isVisible == false)
						continue;

					for (int j = 0; j < 4; j++)
					{
						vertexColors[charInfo.vertexIndex + j].a = 255;
					}

					_personPhraseText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

					await UniTask.Delay(TimeSpan.FromSeconds(_writeDelay), ignoreTimeScale: false, cancellationToken: token);

					await UniTask.WaitWhile(() => _isPaused, cancellationToken: token);
				}
			}
			catch (OperationCanceledException)
			{
				RevealAllText();
			}
			finally
			{
				_isPlaying = false;
				CancelToken();
			}
		}

		private void RevealAllText()
		{
			if (string.IsNullOrEmpty(_personPhraseText.text))
				return;

			_personPhraseText.ForceMeshUpdate();
			var textInfo = _personPhraseText.textInfo;
			var vertexColors = textInfo.meshInfo[0].colors32;

			for (int i = 0; i < textInfo.characterCount; i++)
			{
				var charInfo = textInfo.characterInfo[i];

				if (charInfo.isVisible == false)
					continue;

				for (int j = 0; j < 4; j++)
				{
					vertexColors[charInfo.vertexIndex + j].a = 255;
				}
			}

			_personPhraseText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
		}

		private void CancelToken()
		{
			_typewriterCancellationToken?.Cancel();
			_typewriterCancellationToken?.Dispose();
			_typewriterCancellationToken = null;
		}
	}
}