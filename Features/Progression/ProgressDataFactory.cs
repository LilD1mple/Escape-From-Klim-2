using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.Progression.Interfaces;
using System;
using Zenject;

namespace EFK2.Features.Progression
{
	public sealed class ProgressDataFactory : IProgressDataFactory
	{
		private readonly IDifficultService _difficultService;

		[Inject]
		public ProgressDataFactory(IDifficultService difficultService)
		{
			_difficultService = difficultService;
		}

		public ProgressData Create(int dialogIndex, string progress, string progressSpriteName)
		{
			var date = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
			var title = string.Join(' ', "{0}", date);

			return new ProgressData(
				title,
				date,
				progress,
				progressSpriteName,
				_difficultService.DifficultConfiguration.DifficultName,
				dialogIndex
			);
		}
	}
}
