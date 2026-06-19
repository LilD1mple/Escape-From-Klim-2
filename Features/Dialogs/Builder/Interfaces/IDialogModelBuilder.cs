using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Data.Models;

namespace EFK2.Features.Dialogs.Builder.Interfaces
{
	public interface IDialogModelBuilder
	{
		UniTask<DialogSceneModel> BuildModelAsync(DialogScene sceneAsset);
	}
}
