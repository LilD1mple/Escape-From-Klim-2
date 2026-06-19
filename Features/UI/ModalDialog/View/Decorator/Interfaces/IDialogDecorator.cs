using Cysharp.Threading.Tasks;
using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.ModalDialog.View.Interfaces;

namespace EFK2.Features.UI.ModalDialog.View.Decorator.Interfaces
{
	public interface IDialogDecorator
	{
		void Decorate(IDialogView view, DialogRequest request, UniTaskCompletionSource tcs);
	}
}
