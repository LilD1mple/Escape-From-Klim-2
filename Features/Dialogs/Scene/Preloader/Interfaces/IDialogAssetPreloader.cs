using EFK2.Features.Dialogs.Data.Models;

namespace EFK2.Features.Dialogs.Scenes.Preloader.Interfaces
{
	public interface IDialogAssetPreloader
	{
		void NotifySentenceWillPlay(DialogSceneModel sceneModel, int sentenceIndex);
		void ClearAll();
	}
}
