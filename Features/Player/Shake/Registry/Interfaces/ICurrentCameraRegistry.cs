using UnityEngine;

namespace EFK2.Features.Player.Shake.Registry.Interfaces
{
	public interface ICurrentCameraRegistry
	{
		void Register(Camera camera);
		void Unregister();
	}
}
