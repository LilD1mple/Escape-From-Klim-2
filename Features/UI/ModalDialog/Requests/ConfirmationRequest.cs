using System.Collections.Generic;

namespace EFK2.Features.UI.ModalDialog.Requests
{
	public sealed class ConfirmationRequest : DialogRequest
	{
		public ConfirmationRequest(string title, string message, IReadOnlyList<DialogAction> actions) : base(title, message)
		{
			Actions = actions;
		}

		public IReadOnlyList<DialogAction> Actions { get; }
	}
}
