using Cysharp.Threading.Tasks;
using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.ModalDialog.View.Decorator.Interfaces;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFK2.Features.UI.ModalDialog.View.Interfaces
{
	public interface IDialogView
	{
		TMP_Text TitleText { get; }
		TMP_Text MessageText { get; }
		IReadOnlyList<DialogTextButtonMapping> DialogButtons { get; }

		UniTask ShowAsync(DialogRequest request, IDialogDecorator decorator);
	}

	[Serializable]
	public sealed class DialogTextButtonMapping
	{
		[SerializeField] private Button _button;
		[SerializeField] private ButtonTextViews _simpleButtonTexts;

		public Button Button => _button;
		public ButtonTextViews SimpleButtonTexts => _simpleButtonTexts;

		public void SetNormalText(string text)
		{
			if (SimpleButtonTexts.Normal != null)
			{
				SimpleButtonTexts.Normal.text = text;
			}
		}

		public void SetHighlightedText(string text)
		{
			if (SimpleButtonTexts.Highlighted != null)
			{
				SimpleButtonTexts.Highlighted.text = text;
			}
		}
	}

	[Serializable]
	public sealed class ButtonTextViews
	{
		[SerializeField] private TMP_Text _normalText;
		[SerializeField] private TMP_Text _highlighted;

		public TMP_Text Normal => _normalText;
		public TMP_Text Highlighted => _highlighted;
	}
}
