using UnityEngine.AddressableAssets;

namespace EFK2.Features.GameFlow.Scenes.Interfaces
{
	public interface ISceneTransitionsProvider
	{
		AssetReferenceGameObject GetPrefabReferenceForScene(string sceneKey);
	}
}
