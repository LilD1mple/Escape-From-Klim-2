using EFK2.Features.Difficulties.Data;

namespace EFK2.Features.Difficulties.Interfaces
{
	public interface IDifficultService
	{
		DifficultLevelConfiguration DifficultConfiguration { get; }
		void SetLevelDifficult(DifficultLevelConfiguration configuration);
	}
}
