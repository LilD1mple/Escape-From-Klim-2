using EFK2.Core.Initialization.Progress.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using ZLinq;

namespace EFK2.Core.Initialization.Progress
{
	public sealed class ProgressTracker : IProgressTracker
	{
		public event Action<float> OnTotalProgressChanged;
		public float TotalProgress { get; private set; }

		private readonly float _totalWeight;
		private readonly IReadOnlyList<(IProgressReporter reporter, float weight)> _reporters;

		public ProgressTracker(IReadOnlyList<(IProgressReporter reporter, float weight)> reporters)
		{
			_reporters = reporters;

			_totalWeight = _reporters
				.AsValueEnumerable()
				.Sum(r => r.weight);

			InitializeTracker();
		}

		private void InitializeTracker()
		{
			for (int i = 0; i < _reporters.Count; i++)
			{
				var (reporter, _) = _reporters[i];

				reporter.OnProgressChanged += _ => RecalculateTotalProgress();
			}

			RecalculateTotalProgress();
		}

		private void RecalculateTotalProgress()
		{
			if (_totalWeight <= 0)
			{
				TotalProgress = 1f;
			}
			else
			{
				float currentWeightedProgress = _reporters
					.AsValueEnumerable()
					.Sum(r => r.reporter.Progress * r.weight);

				TotalProgress = currentWeightedProgress / _totalWeight;
			}
			OnTotalProgressChanged?.Invoke(TotalProgress);
		}
	}
}
