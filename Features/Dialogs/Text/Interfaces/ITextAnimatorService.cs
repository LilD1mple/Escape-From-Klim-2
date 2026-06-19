using EFK2.Features.Dialogs.Data.Models;
using EFK2.Features.GameFlow.Pause.Interfaces;

namespace EFK2.Features.Dialogs.Text.Interfaces
{
	public interface ITextAnimatorService : IPauseable
	{
		bool IsPlaying { get; }

		void AnimateSentence(SentenceModel sentence);
		void BreakAnimation();
		void CompleteTextAnimation();
		void ClearText();
	}
}