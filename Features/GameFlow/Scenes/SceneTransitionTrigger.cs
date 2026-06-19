using EFK2.Features.GameFlow.Scenes.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.GameFlow.Scenes
{
	public class SceneTransitionTrigger : MonoBehaviour
	{
		[SerializeField] private AssetReference _sceneReferenceToLoad;
		[SerializeField] private float _minDisplayTime = 1.5f;

		private ISceneLoaderService _sceneLoaderService;

		[Inject]
		public void Construct(ISceneLoaderService sceneLoaderService)
		{
			_sceneLoaderService = sceneLoaderService;
		}

		public void StartTransition()
		{
			_sceneLoaderService.LoadScene(_sceneReferenceToLoad, _minDisplayTime);
		}
	}
}