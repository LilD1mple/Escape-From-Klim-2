namespace EFK2.Features.UI.ModalDialog.Requests
{
	public sealed class MessageRequest : DialogRequest
	{
		public MessageRequest(string title, string message, string closeButtonText = "OK") : base(title, message)
		{
			CloseButtonText = closeButtonText;
		}

		public string CloseButtonText { get; }
	}
}
