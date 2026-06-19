using UnityEngine;
using UnityEngine.Events;

namespace EFK2.Features.Player.Collectables.Items
{
	public class ExitCollectableItem : CollectableItem
	{
		[Header("Events")]
		[SerializeField] private UnityEvent _locationComplete;

		protected override void OnItemCollected(Collider other)
		{
			_locationComplete?.Invoke();
		}

		protected override void OnItemDespawned()
		{
			Destroy(gameObject);
		}
	}
}