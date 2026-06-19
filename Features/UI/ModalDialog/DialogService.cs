using Cysharp.Threading.Tasks;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using EFK2.Features.UI.ModalDialog.View.Decorator.Factory;
using EFK2.Features.UI.ModalDialog.View.Interfaces;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.UI.ModalDialog
{
	public sealed class DialogService : IDialogService, IDialogViewRegister
	{
		private bool _isProcessing = false;

		private IDialogView _dialogView;

		private readonly Queue<DialogRequest> _requestQueue = new();
		private readonly DialogDecoratorFactory _dialogDecoratorFactory;

		[Inject]
		public DialogService(DialogDecoratorFactory dialogDecoratorFactory)
		{
			_dialogDecoratorFactory = dialogDecoratorFactory;
		}

		public void Register(IDialogView dialogView)
		{
			_dialogView = dialogView;
		}

		public void Unregister()
		{
			_dialogView = null;
		}

		public void Request(DialogRequest request)
		{
			_requestQueue.Enqueue(request);
			ProcessQueueAsync().Forget();
		}

		private async UniTaskVoid ProcessQueueAsync()
		{
			if (_isProcessing)
				return;

			_isProcessing = true;

			try
			{
				while (_requestQueue.Count > 0)
				{
					var currentRequest = _requestQueue.Dequeue();

					var decorator = _dialogDecoratorFactory.GetDecorator(currentRequest);

					if (_dialogView != null)
					{
						await _dialogView.ShowAsync(currentRequest, decorator);
					}
					else
					{
						UnityEngine.Debug.LogError($"[{nameof(DialogService)}] Попытка вызова модального диалога без подключенного отображения.");
					}
				}
			}
			finally
			{
				_isProcessing = false;
			}
		}
	}
}
