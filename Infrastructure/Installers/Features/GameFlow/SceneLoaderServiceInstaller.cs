using EFK2.Core.Extensions;
using EFK2.Features.GameFlow.Scenes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.GameFlow
{
	public class SceneLoaderServiceInstaller : MonoInstaller
	{
		[SerializeField] private List<AssetReferenceGameObject> _loadingScreensReferences;
		[SerializeField] private AssetReferenceGameObject _defaultLoadingScreenPrefab;
		[SerializeField] private Transform _loadingScreenParent;

		public override void InstallBindings()
		{
			BindLoadingScreenCache();

			BindLoadingScreenFactory();

			BindSceneLoader();
		}

		private void BindLoadingScreenCache()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<LoadingScreenCache>(_loadingScreensReferences);
		}

		private void BindLoadingScreenFactory()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableLoadingScreenFactory>(_loadingScreenParent);
		}

		private void BindSceneLoader()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<SceneLoaderService>(_defaultLoadingScreenPrefab);
		}
	}
}