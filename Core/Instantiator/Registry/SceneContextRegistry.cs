using EFK2.Core.Instantiate.Registry.Interfaces;
using Zenject;

namespace EFK2.Core.Instantiate.Registry
{
	public sealed class SceneContextRegistry : ISceneContextRegistry
	{
		[Inject]
		public SceneContextRegistry(DiContainer projectContainer)
		{
			ProjectContainer = projectContainer;
		}

		public DiContainer CurrentSceneContainer { get; private set; }
		public DiContainer ProjectContainer { get; }

		public void Register(DiContainer container) => CurrentSceneContainer = container;
		public void Unregister() => CurrentSceneContainer = null;
	}
}
