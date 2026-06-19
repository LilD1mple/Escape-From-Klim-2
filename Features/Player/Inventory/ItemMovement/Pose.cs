using UnityEngine;

namespace EFK2.Features.Player.Inventory.ItemMovement
{
	public struct Pose
	{
		public Vector3 Position;
		public Quaternion Rotation;

		public static Pose identity => new Pose { Position = Vector3.zero, Rotation = Quaternion.identity };

		public static Pose operator +(Pose a, Pose b)
		{
			return new Pose
			{
				Position = a.Position + b.Position,
				Rotation = b.Rotation * a.Rotation
			};
		}
	}
}
