using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.ModalDialog.View.Decorator.Interfaces;
using System;

namespace EFK2.Features.UI.ModalDialog.View.Decorator.Factory
{
	public sealed class DialogDecoratorFactory
	{
		private readonly ConfirmationDialogDecorator _confirmationDecorator = new();
		private readonly MessageDialogDecorator _messageDecorator = new();

		public IDialogDecorator GetDecorator(DialogRequest request) => request switch
		{
			ConfirmationRequest => _confirmationDecorator,
			MessageRequest => _messageDecorator,
			_ => throw new ArgumentOutOfRangeException(nameof(request), $"Нет декоратора для типа {request.GetType()}"),
		};
	}
}
