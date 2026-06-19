using System.Collections.Generic;

namespace EFK2.Features.Progression
{
	public interface IProgressService
	{
		IReadOnlyCollection<ProgressData> GetProgresses();
		void RemoveProgress(ProgressData progressData);
		void AddProgress(int dialogIndex, string progress, string progressSpriteName);
	}
}