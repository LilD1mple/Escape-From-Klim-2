using Cysharp.Threading.Tasks;
using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.ModalDialog.View.Decorator.Interfaces;
using EFK2.Features.UI.ModalDialog.View.Interfaces;

namespace EFK2.Features.UI.ModalDialog.View.Decorator
{
	public sealed class ConfirmationDialogDecorator : IDialogDecorator
	{
		public void Decorate(IDialogView view, DialogRequest request, UniTaskCompletionSource tcs)
		{
			var confirmationRequest = (ConfirmationRequest)request;
			var dialogButtons = view.DialogButtons;

			for (int i = 1; i < dialogButtons.Count; i++)
			{
				dialogButtons[i].Button.gameObject.SetActive(false);
			}

			for (int i = 0; i < confirmationRequest.Actions.Count; i++)
			{
				if (i >= dialogButtons.Count)
					break;

				var button = dialogButtons[i];
				var text = confirmationRequest.Actions[i].Text;
				var action = confirmationRequest.Actions[i].Action;

				dialogButtons[i].SetNormalText(text);
				dialogButtons[i].SetHighlightedText(text);

				button.Button.onClick.RemoveAllListeners();
				button.Button.onClick.AddListener(() =>
				{
					action?.Invoke();
					tcs.TrySetResult();
				});

				button.Button.gameObject.SetActive(true);
			}
		}
	}
}
