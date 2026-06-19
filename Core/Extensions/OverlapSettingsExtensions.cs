using EFK2.Features.Combat.Overlap;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Core.Extensions
{
	public static class OverlapSettingsExtensions
	{
		public static bool TryFind<TComponent>(this OverlapSettings overlapSettings, out TComponent component)
		{
			return TryFindSingleComponent(overlapSettings, out component, HasComponent);
		}

		public static bool TryFind<TComponent>(this OverlapSettings overlapSettings, ICollection<TComponent> results)
		{
			return TryFindManyComponents(results, overlapSettings, HasComponent);
		}

		public static bool TryFindInChildren<TComponent>(this OverlapSettings overlapSettings, ICollection<TComponent> results)
		{
			return TryFindManyComponents(results, overlapSettings, HasComponentInChildren);
		}

		private static bool TryFindSingleComponent<TComponent>(this OverlapSettings overlapSettings,
			out TComponent target, HasComponent<TComponent> hasComponent)
		{
			overlapSettings.PerformOverlap();

			for (var i = 0; i < overlapSettings.Size; i++)
			{
				if (overlapSettings.ConsiderObstacles)
				{
					if (HasObstacleOnTheWay(overlapSettings, i))
					{
						continue;
					}
				}

				if (hasComponent.Invoke(overlapSettings.OverlapResults[i], out target))
				{
					return true;
				}
			}

			target = default;
			return false;
		}

		private static bool TryFindManyComponents<TComponent>(ICollection<TComponent> results,
			OverlapSettings overlapSettings, HasComponent<TComponent> hasComponent)
		{
			results.Clear();
			overlapSettings.PerformOverlap();

			for (var i = 0; i < overlapSettings.Size; i++)
			{
				if (overlapSettings.ConsiderObstacles)
				{
					if (HasObstacleOnTheWay(overlapSettings, i))
					{
						continue;
					}
				}

				if (hasComponent.Invoke(overlapSettings.OverlapResults[i], out var target))
				{
					results.Add(target);
				}
			}

			return results.Count > 0;
		}

		public static void PerformOverlap(this OverlapSettings overlapSettings)
		{
			if (overlapSettings.OverlapPoint == null)
				throw new NullReferenceException(nameof(overlapSettings.OverlapPoint), null);

			Array.Clear(overlapSettings.OverlapResults, 0, overlapSettings.OverlapResults.Length);

			var position = overlapSettings.OverlapPoint.TransformPoint(overlapSettings.Offset);

			switch (overlapSettings.OverlapType)
			{
				case OverlapType.Box: OverlapBox(overlapSettings, position); break;
				case OverlapType.Sphere: OverlapSphere(overlapSettings, position); break;

				default: throw new ArgumentOutOfRangeException(nameof(overlapSettings.OverlapType));
			}
		}

		public static bool HasComponent<T>(Component component, out T target)
		{
			return component.TryGetComponent(out target);
		}

		public static bool HasComponentInChildren<T>(Component component, out T target)
		{
			target = component.GetComponentInChildren<T>();

			return target != null;
		}

		private static void OverlapBox(OverlapSettings overlapSettings, Vector3 position)
		{
			int size =
				Physics.OverlapBoxNonAlloc(
					position, overlapSettings.BoxSize / 2, overlapSettings.OverlapResults,
					overlapSettings.OverlapPoint.rotation, overlapSettings.SearchMask.value);

			overlapSettings.SetOverlapSize(size);
		}

		private static void OverlapSphere(OverlapSettings overlapSettings, Vector3 position)
		{
			int size =
				Physics.OverlapSphereNonAlloc(
					position, overlapSettings.SphereRadius,
					overlapSettings.OverlapResults, overlapSettings.SearchMask.value);

			overlapSettings.SetOverlapSize(size);
		}

		private static bool HasObstacleOnTheWay(OverlapSettings overlapSettings, int id)
		{
			var startPosition = overlapSettings.OverlapPoint.position;
			var colliderPosition = overlapSettings.OverlapResults[id].transform.position;

			return Physics.Linecast(startPosition, colliderPosition, overlapSettings.ObstaclesMask);
		}
	}
}