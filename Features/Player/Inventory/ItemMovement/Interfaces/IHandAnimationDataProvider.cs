using UnityEngine;

namespace EFK2.Features.Player.Inventory.ItemMovement.Interfaces
{
	public interface IHandAnimationDataProvider
	{
		Vector2 MoveInput { get; }
		Vector2 MouseInput { get; }
		Vector3 Velocity { get; }
		bool IsGrounded { get; }
		bool IsRunning { get; }
	}
}
