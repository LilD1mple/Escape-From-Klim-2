using Cysharp.Threading.Tasks;
using EFK2.Features.Difficulties.Data;

namespace EFK2.Features.Difficulties.Provider.Interfaces
{
	public interface IDifficultConfigurationLoader
	{
		UniTask<DifficultLevelConfiguration> LoadDifficultAsync(string difficultName);
	}
}
