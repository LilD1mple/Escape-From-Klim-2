using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Core.Instantiate.Interfaces;
using EFK2.Core.Instantiate.Registry.Interfaces;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Handle.Interfaces;
using EFK2.Core.Providers.Asset.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using Object = UnityEngine.Object;

namespace EFK2.Core.Instantiate
{
	public sealed class AddressableAssetInstantiator : IAssetCreator, IAssetReleaser, IDisposable
	{
		private readonly Dictionary<GameObject, IAssetHandle<GameObject>> _spawnedInstances = new();

		private readonly ISceneContextRegistry _sceneContextRegistry;

		private readonly IAssetLoader<GameObject> _assetLoader;
		private readonly IAssetDisposer<GameObject> _assetDisposer;

		[Inject]
		public AddressableAssetInstantiator(IAssetLoader<GameObject> assetLoader, IAssetDisposer<GameObject> assetDisposer, ISceneContextRegistry sceneContextRegistry)
		{
			_assetLoader = assetLoader;
			_assetDisposer = assetDisposer;
			_sceneContextRegistry = sceneContextRegistry;
		}

		public async UniTask<GameObject> InstantiateAsync(AssetReferenceGameObject reference, Transform parent = null, bool track = true, InstantiationContext context = InstantiationContext.Local)
		{
			if (reference.CheckAssetReferenceForNotNull() == false)
			{
				Debug.LogError($"[{nameof(AddressableAssetInstantiator)}] Попытка инстанцировать ассет через недействительный AssetReference.");
				return null;
			}

			return await InstantiateInternalAsync(reference, parent, track, context);
		}

		public bool ReleaseInstance(GameObject instance)
		{
			if (instance == null)
				return false;

			if (_spawnedInstances.TryGetValue(instance, out var handle))
			{
				handle.OnDispose -= OnPrefabInvalidated;

				_assetDisposer.ReleaseAsset(handle.Key);

				_spawnedInstances.Remove(instance);
			}

			Object.Destroy(instance);

			return true;
		}

		public void Dispose()
		{
			RefealeAllInstances();
		}

		private async UniTask<GameObject> InstantiateInternalAsync(AssetReferenceGameObject assetReference, Transform parent, bool track, InstantiationContext context)
		{
			DiContainer targetContainer;
			Transform actualParent = parent;

			if (context == InstantiationContext.Global)
			{
				targetContainer = _sceneContextRegistry.ProjectContainer;

				if (actualParent != null)
				{
					Debug.LogWarning($"[{nameof(AddressableAssetInstantiator)}] Запрошено создание ГЛОБАЛЬНОГО объекта по ссылке '{assetReference}', но был передан родитель '{actualParent.name}'. " +
									 "Глобальные объекты не могут иметь родителей на сцене. Родитель сброшен в null.");
					actualParent = null;
				}
			}
			else
			{
				targetContainer = _sceneContextRegistry.CurrentSceneContainer;

				if (targetContainer == null)
				{
					Debug.LogError($"[{nameof(AddressableAssetInstantiator)}] Не зарегистрирован DiContainer текущей сцены. Возможно выбран неправильный контекст.");
					return null;
				}
			}

			var prefabHandle = await _assetLoader.LoadAssetAsync(assetReference, track ? CachePolicy.Temporary : CachePolicy.Forever);

			if (prefabHandle == null || prefabHandle.IsValid == false)
				return null;

			var instance = targetContainer.InstantiatePrefab(prefabHandle.Asset, parent);

			if (context == InstantiationContext.Global)
			{
				instance.transform.SetParent(null);
				Object.DontDestroyOnLoad(instance);
			}

			if (track)
			{
				_spawnedInstances[instance] = prefabHandle;
				prefabHandle.OnDispose += OnPrefabInvalidated;
			}

			return instance;
		}

		private void OnPrefabInvalidated(IAssetHandle<GameObject> invalidatedHandle)
		{
			var instancesToDestroy = new List<GameObject>();

			foreach (var pair in _spawnedInstances)
			{
				if (pair.Value == invalidatedHandle)
				{
					instancesToDestroy.Add(pair.Key);
				}
			}

			for (int i = 0; i < instancesToDestroy.Count; i++)
			{
				GameObject instance = instancesToDestroy[i];

				if (instance != null)
				{
					Object.Destroy(instance);
				}

				_spawnedInstances.Remove(instance);
			}
		}

		private void RefealeAllInstances()
		{
			var instances = _spawnedInstances.ToList();

			for (int i = 0; i < instances.Count; i++)
			{
				var pair = instances[i];

				pair.Value.OnDispose -= OnPrefabInvalidated;

				_assetDisposer.ReleaseAsset(pair.Value.Key);

				if (pair.Key != null)
				{
					Object.Destroy(pair.Key);
				}
			}

			_spawnedInstances.Clear();
		}
	}
}
