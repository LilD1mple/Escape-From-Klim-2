using System;

namespace EFK2.Core.Initialization.Progress.Interfaces
{
	public interface IProgressReporter
	{
		event Action<float> OnProgressChanged;
		float Progress { get; }

		void Reset();
	}
}
