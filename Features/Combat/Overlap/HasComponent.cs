using UnityEngine;

namespace EFK2.Features.Combat.Overlap
{
	public delegate bool HasComponent<T>(Component component, out T target);
}