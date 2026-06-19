using UnityEngine;

namespace EFK2.Features.Player.Target.Interfaces
{
	public interface ITargetProvider
	{
		bool TryGetTargetPosition(out Vector3 position);
	}
}
