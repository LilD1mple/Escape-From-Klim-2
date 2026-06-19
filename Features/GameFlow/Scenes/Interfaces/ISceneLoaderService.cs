using UnityEngine.AddressableAssets;

namespace EFK2.Features.GameFlow.Scenes.Interfaces
{
	public interface ISceneLoaderService
	{
		void LoadScene(AssetReference sceneReference, float minDisplayTime = 1.5f, float delayBeforeLoading = 0f);
	}
}
