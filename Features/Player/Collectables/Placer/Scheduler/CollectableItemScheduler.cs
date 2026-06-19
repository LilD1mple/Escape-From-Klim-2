using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Features.Player.Collectables.Items;
using EFK2.Features.Player.Collectables.Placer.Scheduler.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Collectables.Placer.Scheduler
{
	public sealed class CollectableItemScheduler : ICollectableItemScheduler
	{
		private readonly int _maxItemCount;
		private readonly float _spawnInterval;

		private readonly Dictionary<Transform, CollectableItem> _occupiedPoints;
		private readonly IReadOnlyList<AssetReferenceGameObject> _collectableItemPrefabRefs;

		private readonly IPoolObjectSpawner _spawner;

		private float _timer;

		public CollectableItemScheduler(IPoolObjectSpawner spawner, IReadOnlyList<Transform> spawnPoints, IReadOnlyList<AssetReferenceGameObject> collectableItemPrefabRefs, int maxItemCount, float spawnInterval)
		{
			_spawner = spawner;
			_collectableItemPrefabRefs = collectableItemPrefabRefs;
			_maxItemCount = maxItemCount;
			_spawnInterval = spawnInterval;

			_occupiedPoints = spawnPoints.ToDictionary(p => p, p => (CollectableItem)null);
			_timer = _spawnInterval;
		}

		public void Tick(float deltaTime)
		{
			if (_occupiedPoints.Count(kv => kv.Value != null) >= _maxItemCount)
				return;

			_timer -= deltaTime;

			if (_timer <= 0f)
			{
				_timer = _spawnInterval;
				PlaceItemAsync().Forget();
			}
		}

		public void OnItemCollected(CollectableItem item)
		{
			var pair = _occupiedPoints.FirstOrDefault(kv => kv.Value == item);

			if (pair.Key != null)
			{
				_occupiedPoints[pair.Key] = null;
			}
		}

		private async UniTaskVoid PlaceItemAsync()
		{
			var freePoint = FindFreePoint();

			if (freePoint == null)
				return;

			AssetReferenceGameObject collectableItemReference = _collectableItemPrefabRefs.PickRandomElementInCollection();

			var newCollectableItem = await _spawner.SpawnAsync<CollectableItem>(collectableItemReference, freePoint.position, Quaternion.identity);

			if (newCollectableItem != null)
			{
				_occupiedPoints[freePoint] = newCollectableItem;
			}
		}

		private Transform FindFreePoint()
		{
			return _occupiedPoints.FirstOrDefault(p => p.Value == null).Key;
		}
	}
}
