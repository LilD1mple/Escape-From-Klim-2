using Cysharp.Threading.Tasks;
using EFK2.Core.Instantiate.Interfaces;
using EFK2.Features.Player.Inventory.View.Factory.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Inventory.View.Factory
{
	public sealed class InteractableItemViewFactory : IInteractableItemViewCreator, IInteractableItemViewReleaser
	{
		private readonly IAssetCreator _assetCreator;
		private readonly IAssetReleaser _assetReleaser;

		[Inject]
		public InteractableItemViewFactory(IAssetCreator assetCreator, IAssetReleaser assetReleaser)
		{
			_assetCreator = assetCreator;
			_assetReleaser = assetReleaser;
		}

		public async UniTask<InteractableItemView> CreateViewAsync(AssetReferenceGameObject viewReference, Transform parent = null)
		{
			if (viewReference == null || viewReference.RuntimeKeyIsValid() == false)
			{
				Debug.LogError($"[{nameof(InteractableItemViewFactory)}] Попытка инстанцировать отображение по недействительному ключу.");
				return null;
			}

			GameObject createdObject = await _assetCreator.InstantiateAsync(viewReference, parent);

			return createdObject?.GetComponent<InteractableItemView>();
		}

		public void ReleaseView(GameObject view)
		{
			if (view != null)
			{
				_assetReleaser.ReleaseInstance(view);
			}
		}
	}
}
