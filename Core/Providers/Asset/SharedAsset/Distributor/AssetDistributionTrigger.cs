using EFK2.Core.Providers.Asset.Distributor.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace EFK2.Core.Providers.Asset.Distributor
{
	public sealed class AssetDistributionTrigger : IInitializable
	{
		private readonly Scene _currentScene;

		private readonly IAssetDistributor _distributor;

		public AssetDistributionTrigger(IAssetDistributor distributor, Scene currentScene)
		{
			_distributor = distributor;
			_currentScene = currentScene;
		}

		public void Initialize()
		{
			DistributeAssets();
		}

		private void DistributeAssets()
		{
			GameObject[] gameObjects = _currentScene.GetRootGameObjects();

			for (int i = 0; i < gameObjects.Length; i++)
			{
				_distributor.DistributeAssetsFor(gameObjects[i]);
			}
		}
	}
}
