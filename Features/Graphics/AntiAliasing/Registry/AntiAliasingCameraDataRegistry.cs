using EFK2.Features.Graphics.AntiAliasing.Registry.Interfaces;
using System;
using UnityEngine.Rendering.Universal;
using Zenject;

namespace EFK2.Features.Graphics.AntiAliasing
{
	public sealed class AntiAliasingCameraDataRegistry : IInitializable, IDisposable
	{
		private readonly UniversalAdditionalCameraData _cameraDataForThisScene;

		private readonly IAntiAliasingCameraDataRegistry _cameraDataRegistry;

		[Inject]
		public AntiAliasingCameraDataRegistry(IAntiAliasingCameraDataRegistry cameraDataRegistry, UniversalAdditionalCameraData cameraDataForThisScene)
		{
			_cameraDataRegistry = cameraDataRegistry;
			_cameraDataForThisScene = cameraDataForThisScene;
		}

		public void Initialize() => _cameraDataRegistry.RegisterCamera(_cameraDataForThisScene);
		public void Dispose() => _cameraDataRegistry.UnregisterCamera();
	}
}
