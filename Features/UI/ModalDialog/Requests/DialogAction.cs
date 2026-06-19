using System;

namespace EFK2.Features.UI.ModalDialog.Requests
{
	public readonly struct DialogAction
	{
		public DialogAction(string text, Action action)
		{
			Text = text;
			Action = action;
		}

		public string Text { get; }
		public Action Action { get; }
	}
}
