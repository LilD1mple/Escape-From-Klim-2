using Zenject;

namespace EFK2.Core.Instantiate.Registry.Interfaces
{
	public interface ISceneContextRegistry
	{
		DiContainer CurrentSceneContainer { get; }
		DiContainer ProjectContainer { get; }
		void Register(DiContainer container);
		void Unregister();
	}
}
