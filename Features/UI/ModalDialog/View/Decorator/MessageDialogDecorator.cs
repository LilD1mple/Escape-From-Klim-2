using Cysharp.Threading.Tasks;
using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.ModalDialog.View.Decorator.Interfaces;
using EFK2.Features.UI.ModalDialog.View.Interfaces;

namespace EFK2.Features.UI.ModalDialog.View.Decorator
{
	public sealed class MessageDialogDecorator : IDialogDecorator
	{
		public void Decorate(IDialogView view, DialogRequest request, UniTaskCompletionSource tcs)
		{
			var messageRequest = (MessageRequest)request;
			var dialogButtons = view.DialogButtons;

			for (int i = 1; i < dialogButtons.Count; i++)
			{
				dialogButtons[i].Button.gameObject.SetActive(false);
			}

			var closeButton = dialogButtons[0];

			closeButton.SetNormalText(messageRequest.CloseButtonText);
			closeButton.SetHighlightedText(messageRequest.CloseButtonText);

			closeButton.Button.onClick.RemoveAllListeners();
			closeButton.Button.onClick.AddListener(() => tcs.TrySetResult());
			closeButton.Button.gameObject.SetActive(true);
		}
	}
}
