using EFK2.Features.Progression;

namespace EFK2.Features.GameFlow.GameBootstrap.Interfaces
{
	public interface IGameBootstrapper
	{
		void BootstrapFromSave(ProgressData data);
		void BootstrapNewGame(string difficultName);
	}
}
