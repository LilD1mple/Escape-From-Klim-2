using UnityEngine;

namespace EFK2.Features.Spawning.Return.Interfaces
{
	public interface IReturnable
	{
		void ResetAndTeleport(Vector3 position);
	}
}
