using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;
using EFK2.Features.GameFlow.Scenes.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Core.Initialization
{
	public class InitializationBootstrapAwaiter : MonoBehaviour
	{
		[SerializeField] private AssetReference _mainMenuSceneReference;

		private ISceneLoaderService _sceneLoaderService;

		private ISceneInitializationAwaiter _sceneInitializationAwaiter;

		private void Start()
		{
			WaitForInitialization().Forget();
		}

		[Inject]
		public void Construct(ISceneInitializationAwaiter sceneInitializationAwaiter, ISceneLoaderService sceneLoaderService)
		{
			_sceneLoaderService = sceneLoaderService;
			_sceneInitializationAwaiter = sceneInitializationAwaiter;
		}

		private async UniTaskVoid WaitForInitialization()
		{
			await _sceneInitializationAwaiter.Awaitable;

			_sceneLoaderService.LoadScene(_mainMenuSceneReference);
		}
	}
}
