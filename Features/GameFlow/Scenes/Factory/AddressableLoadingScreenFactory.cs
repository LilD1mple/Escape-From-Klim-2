using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Core.Instantiate.Interfaces;
using EFK2.Features.GameFlow.Scenes.Factory.Interfaces;
using EFK2.Features.GameFlow.Scenes.LoadingScreens;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.GameFlow.Scenes
{
	public sealed class AddressableLoadingScreenFactory : ILoadingScreenCreator, ILoadingScreenReleaser
	{
		private readonly Transform _loadingScreenParent;

		private readonly IAssetCreator _assetCreator;
		private readonly IAssetReleaser _assetReleaser;

		[Inject]
		public AddressableLoadingScreenFactory(IAssetCreator assetCreator, IAssetReleaser assetReleaser, Transform loadingScreenParent)
		{
			_assetCreator = assetCreator;
			_assetReleaser = assetReleaser;
			_loadingScreenParent = loadingScreenParent;
		}

		public async UniTask<BaseLoadingScreen> CreateAsync(AssetReferenceGameObject assetReference)
		{
			if (assetReference.CheckAssetReferenceForNotNull() == false)
			{
				Debug.LogError($"[{nameof(AddressableLoadingScreenFactory)}] Попытка инстанцировать префаб по недействительной ссылке.");
				return null;
			}

			GameObject createdPrefab = await _assetCreator.InstantiateAsync(assetReference, _loadingScreenParent);

			BaseLoadingScreen loadingScreen = createdPrefab.GetComponent<BaseLoadingScreen>();

			loadingScreen.OnLoadingScreenCreated();

			return loadingScreen;
		}

		public void Release(BaseLoadingScreen screenInstance)
		{
			if (screenInstance != null)
			{
				_assetReleaser.ReleaseInstance(screenInstance.gameObject);
			}
		}
	}
}
