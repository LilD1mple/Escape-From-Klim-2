using EFK2.Core;
using EFK2.Features.Audio.Player.SFX.Interfaces;
using EFK2.Features.Player.Collectables.Interfaces;
using EFK2.Features.Spawning.Handlers;
using EFK2.Features.Spawning.Handlers.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Collectables.Items
{
	[SelectionBase]
	[RequireComponent(typeof(Collider))]
	public abstract class CollectableItem : MonoBehaviour, ICollectable
	{
		[Header("Audio")]
		[SerializeField] private bool _enablePlaySoundOnCollect = false;
		[SerializeField] private AudioClip _itemCollectedSFX;

		private Collider _currentCollidedObject;

		private IDespawnHandler _despawnHandler;
		private ISFXPlayer _sFXPlayer;

		private void OnTriggerEnter(Collider other)
		{
			if (other.TryGetComponent(out Unit unit))
			{
				_currentCollidedObject = other;

				Collect();
			}
		}

		[Inject]
		public void Construct(IPoolObjectDespawner poolObjectDespawner, ISFXPlayer sFXPlayer)
		{
			_sFXPlayer = sFXPlayer;
			_despawnHandler = new DespawnHandler<CollectableItem>(poolObjectDespawner, this);
		}

		public void Collect()
		{
			OnItemCollected(_currentCollidedObject);

			OnItemDespawned();
		}

		protected virtual void OnItemDespawned()
		{
			_despawnHandler.Despawn();
		}

		protected virtual void OnItemCollected(Collider other)
		{
			if (_enablePlaySoundOnCollect && _itemCollectedSFX != null)
			{
				_sFXPlayer.Play2D(_itemCollectedSFX);
			}
		}
	}
}
