using EFK2.Features.Player.Shake.Registry.Interfaces;
using System;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Shake.Registry
{
	public sealed class ShakeCameraRegistry : IInitializable, IDisposable
	{
		private readonly ICurrentCameraRegistry _registry;
		private readonly Camera _cameraForThisScene;

		[Inject]
		public ShakeCameraRegistry(ICurrentCameraRegistry registry, Camera cameraForThisScene)
		{
			_registry = registry;
			_cameraForThisScene = cameraForThisScene;
		}

		public void Initialize() => _registry.Register(_cameraForThisScene);
		public void Dispose() => _registry.Unregister();
	}
}
