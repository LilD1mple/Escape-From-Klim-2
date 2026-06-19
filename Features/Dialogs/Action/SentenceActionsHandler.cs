using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Actions.Factory;
using EFK2.Features.Dialogs.Actions.Factory.Interfaces;
using EFK2.Features.Dialogs.Actions.Handlers.Interfaces;
using EFK2.Features.Dialogs.Actions.Interfaces;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Data.Models;
using System;
using System.Collections.Generic;
using UnityEngine.UI;

namespace EFK2.Features.Dialogs.Actions
{
	public sealed class SentenceActionsHandler : ISentenceActionsHandler
	{
		private readonly IActionHandlerFactory _actionHandlerFactory;

		public SentenceActionsHandler(Image personImage)
		{
			_actionHandlerFactory = new ActionHandlerFactory(personImage);
		}

		public void HandleActions(SentenceModel currentSentence)
		{
			HandleSentenceActions(currentSentence).Forget();
		}

		private async UniTaskVoid HandleSentenceActions(SentenceModel currentSentence)
		{
			IReadOnlyList<SentenceActions> sentenceActions = currentSentence.Actions;

			for (int i = 0; i < sentenceActions.Count; i++)
			{
				SentenceActions action = sentenceActions[i];

				IActionHandler actionHandler = _actionHandlerFactory.GetActionHandler(action.DialogAction, currentSentence, action);

				actionHandler.Handle();

				await UniTask.Delay(TimeSpan.FromSeconds(action.Duration));
			}
		}
	}
}
