using EFK2.Features.Graphics.AntiAliasing.Interfaces;
using EFK2.Features.Graphics.AntiAliasing.Registry.Interfaces;
using UnityEngine.Rendering.Universal;

namespace EFK2.Features.Graphics.AntiAliasing
{
	public sealed class AntiAliasingService : IAntiAliasingService, IAntiAliasingCameraDataRegistry
	{
		private UniversalAdditionalCameraData _currentCameraData;

		private AntialiasingMode _currentMode = AntialiasingMode.None;

		public void RegisterCamera(UniversalAdditionalCameraData cameraData)
		{
			_currentCameraData = cameraData;
			ApplyModeToCurrentCamera();
		}

		public void UnregisterCamera()
		{
			_currentCameraData = null;
		}

		public void SetAntiAliasingMode(AntialiasingMode mode)
		{
			_currentMode = mode;
			ApplyModeToCurrentCamera();
		}

		private void ApplyModeToCurrentCamera()
		{
			if (_currentCameraData != null)
			{
				_currentCameraData.antialiasing = _currentMode;
			}
		}
	}
}
