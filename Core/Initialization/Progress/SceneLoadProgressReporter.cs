using EFK2.Core.Initialization.Progress.Interfaces;
using System;

namespace EFK2.Core.Initialization.Progress
{
	public sealed class SceneLoadProgressReporter : IProgressReporter
	{
		public event Action<float> OnProgressChanged;
		public float Progress { get; private set; }

		public void SetProgress(float value)
		{
			Progress = value;
			OnProgressChanged?.Invoke(Progress);
		}

		public void Reset() => Progress = 0f;
	}
}
