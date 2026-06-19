using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.View.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.UI.ModalDialog
{
	public class DialogViewRegister : MonoBehaviour
	{
		private IDialogView _dialogView;
		private IDialogViewRegister _register;

		private void OnEnable()
		{
			_register.Register(_dialogView);
		}

		private void OnDisable()
		{
			_register.Unregister();
		}

		[Inject]
		public void Construct(IDialogViewRegister register)
		{
			_register = register;
			_dialogView = GetComponentInChildren<IDialogView>();
		}
	}
}
