using System;

namespace EFK2.Core.Initialization.Progress.Interfaces
{
	public interface IProgressTracker
	{
		event Action<float> OnTotalProgressChanged;
		float TotalProgress { get; }
	}
}
