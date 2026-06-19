using EFK2.Core.SaveLoad.Repositories.Interfaces;
using EFK2.Features.Progression.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using Zenject;
using ZLinq;

namespace EFK2.Features.Progression
{
	public sealed class ProgressService : IProgressService
	{
		private readonly IProgressRepository _progressRepository;
		private readonly IProgressDataFactory _progressDataFactory;

		[Inject]
		public ProgressService(IProgressRepository progressRepository, IProgressDataFactory progressDataFactory)
		{
			_progressRepository = progressRepository;
			_progressDataFactory = progressDataFactory;
		}

		public IReadOnlyCollection<ProgressData> GetProgresses()
		{
			return _progressRepository
				.GetProgresses()
				.AsValueEnumerable()
				.Reverse()
				.ToList();
		}

		public void AddProgress(int dialogIndex, string progress, string progressSpriteName)
		{
			var progresses = _progressRepository.GetProgresses().ToList();
			var newProgress = _progressDataFactory.Create(dialogIndex, progress, progressSpriteName);

			progresses.Add(newProgress);

			_progressRepository.SaveProgresses(progresses);
		}

		public void RemoveProgress(ProgressData progressData)
		{
			var progresses = _progressRepository.GetProgresses().ToList();

			progresses.RemoveAll(p => p.Date == progressData.Date);

			_progressRepository.SaveProgresses(progresses);
		}
	}
}