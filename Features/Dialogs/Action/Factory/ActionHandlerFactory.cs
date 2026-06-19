using EFK2.Features.Dialogs.Actions.Factory.Interfaces;
using EFK2.Features.Dialogs.Actions.Handlers;
using EFK2.Features.Dialogs.Actions.Handlers.Interfaces;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Data.Models;
using System;
using UnityEngine.UI;

namespace EFK2.Features.Dialogs.Actions.Factory
{
	public sealed class ActionHandlerFactory : IActionHandlerFactory
	{
		private readonly Image _personImage;

		public ActionHandlerFactory(Image personImage)
		{
			_personImage = personImage;
		}

		public IActionHandler GetActionHandler(DialogActions dialogActions, SentenceModel currentSentence, in SentenceActions sentenceActions) => dialogActions switch
		{
			DialogActions.Appearance => new AppearanceActionHandler(_personImage, sentenceActions.Duration),
			DialogActions.Disappearance => new DisappearanceActionHandler(_personImage, sentenceActions.Duration),
			DialogActions.SpriteChange => new SpriteChangeActionHandler(_personImage, currentSentence.Speaker.Sprite),
			_ => throw new ArgumentOutOfRangeException(nameof(sentenceActions)),
		};
	}
}
