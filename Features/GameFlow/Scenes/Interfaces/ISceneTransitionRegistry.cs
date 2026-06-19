namespace EFK2.Features.GameFlow.Scenes.Interfaces
{
	public interface ISceneTransitionRegistry
	{
		void RegisterProvider(ISceneTransitionsProvider provider);
		void UnregisterProvider();
	}
}
