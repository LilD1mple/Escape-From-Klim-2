using EFK2.Core.Initialization.Interfaces;
using EFK2.Core.Instantiate.Registry.Interfaces;
using Zenject;

namespace EFK2.Core.Instantiate.Registry
{
	public sealed class ContainerRegister : ISyncInitializable, ILateDisposable
	{
		private readonly ISceneContextRegistry _registry;
		private readonly DiContainer _container;

		[Inject]
		public ContainerRegister(ISceneContextRegistry registry, DiContainer container)
		{
			_registry = registry;
			_container = container;
		}

		public void SyncInitialize() => _registry.Register(_container);
		public void LateDispose() => _registry.Unregister();
	}
}
