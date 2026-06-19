using Pathfinding;
using UnityEngine;

namespace EFK2.Core.Extensions
{
	public static class AIExtensions
	{
		public static bool IsWithinDistance(this Transform transform, Transform target, float distance, Comparison comparison = Comparison.LessThan)
		{
			bool result = target.IsWithinDistanceSqr(transform, distance);
			return comparison == Comparison.LessThan ? result : result == false;
		}

		public static bool IsAttackPossible(this Transform transform, Transform target)
		{
			GraphNode aiNode = AstarPath.active.GetNearest(transform.position).node;
			GraphNode playerNode = AstarPath.active.GetNearest(target.position).node;

			if (aiNode == null || playerNode == null)
			{
				return false;
			}

			if (PathUtilities.IsPathPossible(aiNode, playerNode) == false)
			{
				return false;
			}

			return true;
		}

	}

	public enum Comparison : byte
	{
		LessThan,
		GreaterThan
	}
}
