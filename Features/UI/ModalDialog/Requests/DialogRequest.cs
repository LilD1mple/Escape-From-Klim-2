namespace EFK2.Features.UI.ModalDialog.Requests
{
	public abstract class DialogRequest
	{
		protected DialogRequest(string title, string message)
		{
			Title = title;
			Message = message;
		}

		public string Title { get; }
		public string Message { get; }
	}
}
