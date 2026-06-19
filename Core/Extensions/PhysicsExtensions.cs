using UnityEngine;

namespace EFK2.Core.Extensions
{
	public static class PhysicsExtensions
	{
		public static bool RaycastTarget(this Transform startPoint, Transform target, float maxDistance, LayerMask layer)
		{
			return Physics.Raycast(startPoint.position, (target.position - startPoint.position).normalized, maxDistance, layer);
		}

		public static bool OverlapSphere(this Camera camera, float raduis, float distance, LayerMask layerMask, out RaycastHit result)
		{
			return Physics.SphereCast(camera.transform.position, raduis, camera.transform.forward, out result, distance, layerMask);
		}

		public static bool IsWithinDistance(this Transform self, Transform target, float maxDistance)
		{
			return Vector3.Distance(self.position, target.position) < maxDistance;
		}

		public static bool IsWithinDistanceSqr(this Transform self, Transform target, float maxDistance)
		{
			float maxDistanceSqr = maxDistance * maxDistance;

			return CalculateSqrDistance(self, target) < maxDistanceSqr;
		}

		public static bool IsWithinSqrDistance(this Transform self, Transform target, float maxDistanceSqr)
		{
			return CalculateSqrDistance(self, target) < maxDistanceSqr;
		}

		public static float CalculateSqrDistance(this Transform self, Transform target)
		{
			return (self.position - target.position).sqrMagnitude;
		}
	}
}
