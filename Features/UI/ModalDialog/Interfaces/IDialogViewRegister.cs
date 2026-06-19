using EFK2.Features.UI.ModalDialog.View.Interfaces;

namespace EFK2.Features.UI.ModalDialog.Interfaces
{
	public interface IDialogViewRegister
	{
		void Register(IDialogView dialogView);
		void Unregister();
	}
}
