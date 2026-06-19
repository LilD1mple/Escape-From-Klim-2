using UnityEngine.Rendering.Universal;

namespace EFK2.Features.Graphics.AntiAliasing.Registry.Interfaces
{
	public interface IAntiAliasingCameraDataRegistry
	{
		void RegisterCamera(UniversalAdditionalCameraData cameraData);
		void UnregisterCamera();
	}
}
