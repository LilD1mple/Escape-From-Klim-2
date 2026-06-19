using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Core.Initialization.Late.Interfaces;
using EFK2.Core.Initialization.Progress.Interfaces;
using EFK2.Core.Initialization.Tracker;
using EFK2.Core.Initialization.Tracker.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;
using ZLinq;
using Object = UnityEngine.Object;

namespace EFK2.Core.Initialization
{
	public sealed class SceneInitializer : ISceneInitializer, IProgressReporter
	{
		private readonly IInitializationTracker _initializationTracker;

		public event Action<float> OnProgressChanged;

		public SceneInitializer()
		{
			_initializationTracker = new InitializationTracker();
		}

		public float Progress { get; private set; }

		public async UniTask InitializeSceneAsync(Scene scene)
		{
			if (scene.IsValid() == false)
			{
				Debug.LogError($"[{nameof(SceneInitializer)}] Попытка инициализировать недействительную сцену '{scene.name}'.");
				return;
			}

			try
			{
				Debug.Log($"[{nameof(SceneInitializer)}] Начинаю этап синхронной инициализации для сцены '{scene.name}'...");

				var syncToRun = FindInitializables<ISyncInitializable>(scene);

				ExecuteSyncInitialization(syncToRun);

				Debug.Log($"[{nameof(SceneInitializer)}] Этап синхронной инициализации завершен.");
				Debug.Log($"[{nameof(SceneInitializer)}] Начинаю этап асинхронной инициализации...");

				var asyncToRun = FindInitializables<IAsyncInitializable>(scene);

				await ExecuteAsyncInitialization(asyncToRun);

				Debug.Log($"[{nameof(SceneInitializer)}] Этап асинхронной инициализации завершен.");
				Debug.Log($"[{nameof(SceneInitializer)}] Начинаю этап отложенной инициализации...");

				var lateToRun = FindInitializables<ILateInitializable>(scene);

				ExecuteLateInitialization(lateToRun);

				Debug.Log($"[{nameof(SceneInitializer)}] Этап отложенной инициализации завершен.");
			}
			finally
			{
				SetProgress(1f);
			}
		}

		public void Reset()
		{
			SetProgress(0f);
		}

		private List<T> FindInitializables<T>(Scene scene) where T : class
		{
			var candidates = new List<T>();

			FindInitializablesFromScene(in scene, candidates);
			FindInitializablesFromContext(in scene, candidates);

			return candidates
				.AsValueEnumerable()
				.Distinct()
				.ToList();
		}

		private void FindInitializablesFromScene<T>(in Scene scene, List<T> allInitializables) where T : class
		{
			var monoInitializables = scene
				.GetRootGameObjects()
				.AsValueEnumerable()
				.SelectMany(go => go.GetComponentsInChildren<T>(true))
				.ToList();

			for (int i = 0; i < monoInitializables.Count; i++)
			{
				T monoInitializable = monoInitializables[i];

				if (_initializationTracker.IsInitialized(monoInitializable) == false)
				{
					allInitializables.Add(monoInitializable);
				}
				else
				{
					Debug.Log($"[{nameof(SceneInitializer)}] MonoBehaviour {monoInitializable.GetType().Name} уже был проинициализирован. Он будет пропущен.");
				}
			}
		}

		private void FindInitializablesFromContext<T>(in Scene scene, List<T> allInitializables) where T : class
		{
			var sceneContext = scene
				.GetRootGameObjects()
				.AsValueEnumerable()
				.Select(go => go.GetComponentInChildren<SceneContext>(true))
				.FirstOrDefault(sc => sc != null);

			if (sceneContext != null)
			{
				var nonMonoInitializables = sceneContext.Container.ResolveAll<T>();

				for (int i = 0; i < nonMonoInitializables.Count; i++)
				{
					T nonMonoInitializable = nonMonoInitializables[i];

					if (nonMonoInitializable is not Object && _initializationTracker.IsInitialized(nonMonoInitializable) == false)
					{
						allInitializables.Add(nonMonoInitializable);
					}
					else if (nonMonoInitializable is Object obj && _initializationTracker.IsInitialized(obj))
					{
						Debug.Log($"[{nameof(SceneInitializer)}] MonoBehaviour {nonMonoInitializable.GetType().Name} уже был проинициализирован. Он будет пропущен.");
					}
				}
			}
		}

		private async UniTask ExecuteAsyncInitialization(List<IAsyncInitializable> initializables)
		{
			if (initializables.Count == 0)
				return;

			int completedCount = 0;
			var tasks = initializables.Select(async initializable =>
			{
				_initializationTracker.MarkInitialized(initializable);
				await initializable.InitializeAsync();

				System.Threading.Interlocked.Increment(ref completedCount);
				SetProgress((float)completedCount / initializables.Count * 0.9f);
			}).ToList();

			await UniTask.WhenAll(tasks);
		}

		private void ExecuteSyncInitialization(List<ISyncInitializable> initializables)
		{
			if (initializables.Count == 0)
				return;

			for (int i = 0; i < initializables.Count; i++)
			{
				_initializationTracker.MarkInitialized(initializables[i]);
				initializables[i].SyncInitialize();
			}
		}

		private void ExecuteLateInitialization(List<ILateInitializable> initializables)
		{
			if (initializables.Count == 0)
				return;

			for (int i = 0; i < initializables.Count; i++)
			{
				_initializationTracker.MarkInitialized(initializables[i]);
				initializables[i].Initialize();
			}
		}

		private void SetProgress(float value)
		{
			Progress = value;
			OnProgressChanged?.Invoke(Progress);
		}
	}
}
