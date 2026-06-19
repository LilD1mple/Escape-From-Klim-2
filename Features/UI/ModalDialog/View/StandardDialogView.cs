using Cysharp.Threading.Tasks;
using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.ModalDialog.View.Decorator.Interfaces;
using EFK2.Features.UI.ModalDialog.View.Interfaces;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace EFK2.Features.UI.ModalDialog.View
{
	public class StandardDialogView : MonoBehaviour, IDialogView
	{
		[Header("Source")]
		[SerializeField] private GameObject _pauseWindow;

		[Header("Texts")]
		[SerializeField] private TMP_Text _titleText;
		[SerializeField] private TMP_Text _messageText;

		[Header("Buttons")]
		[SerializeField] private List<DialogTextButtonMapping> _dialogTextButtons;

		public TMP_Text TitleText => _titleText;
		public TMP_Text MessageText => _messageText;
		public IReadOnlyList<DialogTextButtonMapping> DialogButtons => _dialogTextButtons;

		public async UniTask ShowAsync(DialogRequest request, IDialogDecorator decorator)
		{
			var tcs = new UniTaskCompletionSource();

			_titleText.text = request.Title;
			_messageText.text = request.Message;

			decorator.Decorate(this, request, tcs);

			ShowDialog();
			await tcs.Task;
			HideDialog();
		}

		private void ShowDialog()
		{
			_pauseWindow.SetActive(true);
		}

		private void HideDialog()
		{
			_pauseWindow.SetActive(false);
		}
	}
}
