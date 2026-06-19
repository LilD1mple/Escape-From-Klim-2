using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;
using EFK2.Core.Initialization.Interfaces;
using UnityEngine.SceneManagement;
using Zenject;

namespace EFK2.Core.Initialization
{
	public sealed class SceneInitializationTrigger : IInitializable
	{
		private readonly Scene _currentScene;

		private readonly ISceneInitializer _sceneInitializer;
		private readonly ISceneInitializationNotifier _initializationNotifier;

		public SceneInitializationTrigger(ISceneInitializer sceneInitializer, ISceneInitializationNotifier initializationNotifier, Scene scene)
		{
			_sceneInitializer = sceneInitializer;
			_initializationNotifier = initializationNotifier;
			_currentScene = scene;
		}

		public void Initialize()
		{
			InitializeSceneAndNotifyAsync().Forget();
		}

		private async UniTaskVoid InitializeSceneAndNotifyAsync()
		{
			await _sceneInitializer.InitializeSceneAsync(_currentScene);

			_initializationNotifier.SignalCompletion();
		}
	}
}
