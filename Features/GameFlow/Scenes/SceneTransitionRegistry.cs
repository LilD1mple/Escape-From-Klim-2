using EFK2.Features.GameFlow.Scenes.Interfaces;
using System;
using Zenject;

namespace EFK2.Features.GameFlow.Scenes
{
	public sealed class SceneTransitionRegistry : IInitializable, IDisposable
	{
		private readonly ISceneTransitionRegistry _registry;
		private readonly ISceneTransitionsProvider _provider;

		[Inject]
		public SceneTransitionRegistry(ISceneTransitionRegistry registry, ISceneTransitionsProvider provider)
		{
			_registry = registry;
			_provider = provider;
		}

		public void Initialize() => _registry.RegisterProvider(_provider);
		public void Dispose() => _registry.UnregisterProvider();
	}
}
