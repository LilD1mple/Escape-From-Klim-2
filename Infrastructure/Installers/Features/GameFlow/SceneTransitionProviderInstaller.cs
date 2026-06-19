using EFK2.Core.Extensions;
using EFK2.Features.GameFlow.Scenes;
using EFK2.Features.GameFlow.Scenes.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.GameFlow
{
	public class SceneTransitionProviderInstaller : MonoInstaller
	{
		[SerializeField] private List<GroupedSceneTransitionMapping> _sceneTransitionGroups;

		public override void InstallBindings()
		{
			BindProvider();

			BindRegistry();
		}

		private void BindProvider()
		{
			var transitionsMap = new Dictionary<string, AssetReferenceGameObject>();

			for (int i = 0; i < _sceneTransitionGroups.Count; i++)
			{
				GroupedSceneTransitionMapping group = _sceneTransitionGroups[i];

				if (group.LoadingScreenPrefabReference == null || group.SceneReferences == null)
					continue;

				for (int j = 0; j < group.SceneReferences.Count; j++)
				{
					AssetReference sceneRef = group.SceneReferences[j];

					if (sceneRef.RuntimeKeyIsValid())
					{
						transitionsMap[sceneRef.AssetGUID] = group.LoadingScreenPrefabReference;
					}
				}
			}

			Container.BindInterfaceImplementationSingleLazyWithArguments<ISceneTransitionsProvider, SceneTransitionsProvider>(transitionsMap);
		}

		private void BindRegistry()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<SceneTransitionRegistry>();
		}
	}

	[Serializable]
	public sealed class GroupedSceneTransitionMapping
	{
		[SerializeField] private List<AssetReference> _sceneReferences;
		[SerializeField] private AssetReferenceGameObject _loadingScreenPrefabReference;

		public List<AssetReference> SceneReferences => _sceneReferences;
		public AssetReferenceGameObject LoadingScreenPrefabReference => _loadingScreenPrefabReference;
	}
}
