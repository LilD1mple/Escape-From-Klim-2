using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Core.Initialization.Progress;
using EFK2.Core.Initialization.Progress.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Scenes.Factory.Interfaces;
using EFK2.Features.GameFlow.Scenes.Interfaces;
using EFK2.Features.GameFlow.Scenes.LoadingScreens;
using System;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using Zenject;

namespace EFK2.Features.GameFlow.Scenes
{
	public sealed class SceneLoaderService : ISceneLoaderService, ISceneTransitionRegistry, IInitializable, IDisposable
	{
		private bool _isSceneLoading = false;

		private ISceneTransitionsProvider _currentProvider;

		private readonly AssetReferenceGameObject _defaultLoadingScreenPrefabRef;

		private readonly PauseService _pauseService;

		private readonly ILoadingScreenCreator _loadingScreenCreator;
		private readonly ILoadingScreenReleaser _loadingScreenReleaser;

		private readonly ISceneInitializationAwaiter _sceneInitializationAwaiter;
		private readonly ISceneInitializationNotifier _sceneInitializationNotifier;
		private readonly ISceneInitializer _sceneInitializer;

		private const float ProgressPartOfSceneLoader = 0.5f;
		private const float ProgressPartOfSceneInitializer = 0.5f;

		[Inject]
		public SceneLoaderService(
			ISceneInitializationAwaiter sceneInitializationAwaiter, ISceneInitializationNotifier sceneInitializationNotifier,
			ISceneInitializer sceneInitializer, ILoadingScreenCreator loadingScreenCreator,
			ILoadingScreenReleaser loadingScreenReleaser, PauseService pauseService, AssetReferenceGameObject baseLoadingScreen)
		{
			_defaultLoadingScreenPrefabRef = baseLoadingScreen;
			_sceneInitializationAwaiter = sceneInitializationAwaiter;
			_sceneInitializationNotifier = sceneInitializationNotifier;
			_sceneInitializer = sceneInitializer;
			_loadingScreenCreator = loadingScreenCreator;
			_loadingScreenReleaser = loadingScreenReleaser;
			_pauseService = pauseService;
		}

		public void Initialize()
		{
			_pauseService.PauseRequest += HandlePauseRequest;
		}

		public void Dispose()
		{
			_pauseService.PauseRequest -= HandlePauseRequest;
		}

		public void LoadScene(AssetReference sceneReference, float minDisplayTime = 1.5f, float delayBeforeLoading = 0f)
		{
			if (_isSceneLoading)
				return;

			LoadSceneInternalAsync(sceneReference, minDisplayTime, delayBeforeLoading).Forget();
		}

		public void RegisterProvider(ISceneTransitionsProvider provider)
		{
			_currentProvider = provider;
		}

		public void UnregisterProvider()
		{
			_currentProvider = null;
		}

		private async UniTask LoadSceneInternalAsync(AssetReference sceneReference, float minDisplayTime, float delayBeforeLoading)
		{
			_isSceneLoading = true;

			try
			{
				if (delayBeforeLoading > 0f)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(delayBeforeLoading));
				}

				BaseLoadingScreen screenInstance = await PrepareAndShowLoadingScreenAsync(sceneReference);

				if (screenInstance == null)
				{
					_isSceneLoading = false;
					return;
				}

				var (tracker, sceneLoadReporter) = SetupProgressTracking(screenInstance);

				await LoadSceneWithProgressAsync(sceneReference, sceneLoadReporter);
				await InitializeSceneContentAsync(minDisplayTime);

				await FinalizeAndHideLoadingScreenAsync(tracker, screenInstance);
			}
			finally
			{
				_isSceneLoading = false;
			}
		}

		private async UniTask<BaseLoadingScreen> PrepareAndShowLoadingScreenAsync(AssetReference sceneReference)
		{
			var assetRefToLoad = _currentProvider?.GetPrefabReferenceForScene(sceneReference.AssetGUID) ?? _defaultLoadingScreenPrefabRef;

			BaseLoadingScreen screenInstance = await _loadingScreenCreator.CreateAsync(assetRefToLoad);

			if (screenInstance == null)
				return null;

			await screenInstance.Show();

			return screenInstance;
		}

		private (ProgressTracker tracker, SceneLoadProgressReporter reporter) SetupProgressTracking(BaseLoadingScreen screenInstance)
		{
			var sceneLoadReporter = new SceneLoadProgressReporter();
			var sceneInitializer = _sceneInitializer as IProgressReporter;

			sceneLoadReporter.Reset();
			sceneInitializer.Reset();

			var tracker = new ProgressTracker(new List<(IProgressReporter reporter, float weight)>()
			{
				(sceneLoadReporter, ProgressPartOfSceneLoader),
				(sceneInitializer, ProgressPartOfSceneInitializer)
			});

			tracker.OnTotalProgressChanged += screenInstance.SetProgress;
			screenInstance.SetProgress(0f);

			return (tracker, sceneLoadReporter);
		}

		private async UniTask<SceneInstance> LoadSceneWithProgressAsync(AssetReference sceneReference, SceneLoadProgressReporter reporter)
		{
			_sceneInitializationNotifier.Reset();

			var sceneHandle = Addressables.LoadSceneAsync(sceneReference, LoadSceneMode.Single);

			UpdateLoadProgress(sceneHandle, reporter).Forget();

			return await sceneHandle;
		}

		private async UniTask InitializeSceneContentAsync(float minDisplayTime)
		{
			var minTimeTask = UniTask.Delay(TimeSpan.FromSeconds(minDisplayTime));

			await UniTask.WhenAll(_sceneInitializationAwaiter.Awaitable, minTimeTask);
		}

		private async UniTask FinalizeAndHideLoadingScreenAsync(ProgressTracker tracker, BaseLoadingScreen screenInstance)
		{
			tracker.OnTotalProgressChanged -= screenInstance.SetProgress;

			await screenInstance.Hide();

			_loadingScreenReleaser.Release(screenInstance);
		}

		private async UniTask UpdateLoadProgress(AsyncOperationHandle sceneHandle, SceneLoadProgressReporter sceneLoadReporter)
		{
			while (sceneHandle.IsDone == false)
			{
				sceneLoadReporter.SetProgress(sceneHandle.PercentComplete);
				await UniTask.Yield();
			}

			sceneLoadReporter.SetProgress(1f);
		}

		private bool HandlePauseRequest()
		{
			return _isSceneLoading == false;
		}
	}
}