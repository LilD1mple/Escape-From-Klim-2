using EFK2.Features.Dialogs.Actions.Handlers.Interfaces;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Data.Models;

namespace EFK2.Features.Dialogs.Actions.Factory.Interfaces
{
	public interface IActionHandlerFactory
	{
		IActionHandler GetActionHandler(DialogActions dialogActions, SentenceModel sentenceModel, in SentenceActions sentenceActions);
	}
}
