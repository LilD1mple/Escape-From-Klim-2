using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Data;

namespace EFK2.Features.Dialogs.Provider.Interfaces
{
	public interface IDialogSceneLoader
	{
		UniTask<DialogScene> LoadDialogSceneAsync(DialogDefinition definition);
	}
}
