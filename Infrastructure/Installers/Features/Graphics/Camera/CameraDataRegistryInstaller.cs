using EFK2.Core.Extensions;
using EFK2.Features.Graphics.AntiAliasing;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Graphics
{
	public class CameraDataRegistryInstaller : MonoInstaller
	{
		[SerializeField] private UniversalAdditionalCameraData _cameraData;

		public override void InstallBindings()
		{
			BindCameraRegistry();
		}

		private void BindCameraRegistry()
		{
			Container.BindInterfacesAndSelfToSingleLazyWithArguments<AntiAliasingCameraDataRegistry>(_cameraData);
		}
	}
}
