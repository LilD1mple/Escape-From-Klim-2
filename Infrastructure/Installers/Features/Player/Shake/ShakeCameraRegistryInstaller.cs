using EFK2.Core.Extensions;
using EFK2.Features.Player.Shake.Registry;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class ShakeCameraRegistryInstaller : MonoInstaller
	{
		[SerializeField] private Camera _camera;

		public override void InstallBindings()
		{
			BindCameraRegistry();
		}

		private void BindCameraRegistry()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<ShakeCameraRegistry>(_camera);
		}
	}
}
