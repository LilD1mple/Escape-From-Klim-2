using EFK2.Features.GameFlow.Scenes.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.GameFlow.Scenes
{
	public sealed class SceneTransitionsProvider : ISceneTransitionsProvider
	{
		private readonly Dictionary<string, AssetReferenceGameObject> _transitions;

		public SceneTransitionsProvider(Dictionary<string, AssetReferenceGameObject> transitions)
		{
			_transitions = transitions;
		}

		public AssetReferenceGameObject GetPrefabReferenceForScene(string sceneKey)
		{
			_transitions.TryGetValue(sceneKey, out var prefab);

			if (prefab == null)
				throw new ArgumentOutOfRangeException(nameof(prefab));

			return prefab;
		}
	}
}
