using EFK2.Features.Dialogs.Data.Models;

namespace EFK2.Features.Dialogs.Scenes.Player.Interfaces
{
	public interface IDialogScenePlayer
	{
		bool IsPlaying { get; }
		void PlaySentence(SentenceModel sentence);
		void BreakCurrentSentence();
		void CompleteTextAnimation();
	}
}