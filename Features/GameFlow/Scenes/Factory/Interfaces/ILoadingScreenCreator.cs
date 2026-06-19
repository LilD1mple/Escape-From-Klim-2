using Cysharp.Threading.Tasks;
using EFK2.Features.GameFlow.Scenes.LoadingScreens;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.GameFlow.Scenes.Factory.Interfaces
{
	public interface ILoadingScreenCreator
	{
		UniTask<BaseLoadingScreen> CreateAsync(AssetReferenceGameObject assetReference);
	}
}
