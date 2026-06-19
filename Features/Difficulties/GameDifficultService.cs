using EFK2.Features.Difficulties.Data;
using EFK2.Features.Difficulties.Interfaces;

namespace EFK2.Features.Difficulties
{
	public sealed class GameDifficultService : IDifficultService
	{
		private DifficultLevelConfiguration _difficultLevel;

		public DifficultLevelConfiguration DifficultConfiguration => _difficultLevel;

		public void SetLevelDifficult(DifficultLevelConfiguration configuration) => _difficultLevel = configuration;
	}
}