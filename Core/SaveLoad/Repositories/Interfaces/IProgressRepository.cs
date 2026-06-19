using EFK2.Features.Progression;
using System.Collections.Generic;

namespace EFK2.Core.SaveLoad.Repositories.Interfaces
{
	public interface IProgressRepository
	{
		void SaveProgresses(IReadOnlyCollection<ProgressData> progressDatas);
		IReadOnlyCollection<ProgressData> GetProgresses();
	}
}
