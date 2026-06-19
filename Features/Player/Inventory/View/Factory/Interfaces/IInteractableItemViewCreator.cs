using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Inventory.View.Factory.Interfaces
{
	public interface IInteractableItemViewCreator
	{
		UniTask<InteractableItemView> CreateViewAsync(AssetReferenceGameObject viewReference, Transform parent = null);
	}
}
