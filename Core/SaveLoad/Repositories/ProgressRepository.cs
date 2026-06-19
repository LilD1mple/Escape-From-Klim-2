using EFK2.Core.SaveLoad.IO.Interfaces;
using EFK2.Core.SaveLoad.Repositories.Interfaces;
using EFK2.Features.Progression;
using System.Collections.Generic;
using System.Linq;
using Zenject;

namespace EFK2.Core.SaveLoad.Repositories
{
	public sealed class ProgressRepository : BaseRepository, IProgressRepository
	{
		private const string ProgressesSavedKey = "Progresses";
		private const string ProgressesFileName = "SavedProgresses.es3";

		[Inject]
		public ProgressRepository(ISecuredSaveLoadService saveLoadService) : base(saveLoadService) { }

		public void SaveProgresses(IReadOnlyCollection<ProgressData> progressDatas)
		{
			SaveInternal(ProgressesSavedKey, progressDatas.ToList(), ProgressesFileName);
		}

		public IReadOnlyCollection<ProgressData> GetProgresses()
		{
			return LoadInternal(ProgressesSavedKey, new List<ProgressData>(), ProgressesFileName);
		}
	}
}
