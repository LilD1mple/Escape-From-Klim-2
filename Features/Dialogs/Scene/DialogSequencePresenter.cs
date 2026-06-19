using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Dialogs.Builder.Interfaces;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Launch.Interfaces;
using EFK2.Features.Dialogs.Provider.Interfaces;
using EFK2.Features.Dialogs.Scenes.Orchestrator.Interfaces;
using EFK2.Features.Dialogs.Scenes.Registry;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.GameFlow.Scenes.Interfaces;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using Zenject;

namespace EFK2.Features.Dialogs.Scenes
{
	public class DialogSequencePresenter : MonoBehaviour, IAsyncInitializable, IEventReceiver<LanguageChangedSignal>, IPauseable
	{
		[Header("Story")]
		[SerializeField] private DialogDefinition _startDialogDefinition;
		[SerializeField] private DialogDefinitionRegistry _dialogDefinitionRegistry;

		[Header("After Story")]
		[SerializeField] private UnityEvent _sequenceEndCallaback;

		private bool _started = false;
		private bool _isPaused = false;
		private bool _isSequenceFinished = false;

		private AssetReference _nextSceneAfterDialog;

		private PauseService _pauseService;
		private EventBus _eventBus;

		private IDialogLaunchService _dialogLaunchService;
		private IDialogFlowOrchestrator _flowOrchestrator;
		private IDialogModelBuilder _modelBuilder;
		private IDialogSceneLoader _dialogSceneLoader;

		private IInputEventProvider _inputEventProvider;
		private ISceneLoaderService _sceneLoaderService;

		private readonly UniqueId _uniqueId = new();

		public UniqueId Id => _uniqueId;

		private const float MinDisplayTime = 2.5f;
		private const float DelayBeforeLoading = 3.5f;

		[Inject]
		public void Construct(
			IDialogFlowOrchestrator flowOrchestrator, IInputEventProvider inputEventProvider,
			ISceneLoaderService sceneLoaderService, IDialogLaunchService dialogLaunchService, IDialogModelBuilder modelBuilder,
			IDialogSceneLoader dialogSceneLoader, PauseService pauseService, EventBus eventBus)
		{
			_flowOrchestrator = flowOrchestrator;
			_inputEventProvider = inputEventProvider;
			_sceneLoaderService = sceneLoaderService;
			_dialogLaunchService = dialogLaunchService;
			_dialogSceneLoader = dialogSceneLoader;
			_modelBuilder = modelBuilder;
			_pauseService = pauseService;
			_eventBus = eventBus;
		}

		public async UniTask InitializeAsync()
		{
			AfterDialogTransitionMapping afterDialogTransitionMapping = _dialogDefinitionRegistry.GetDialogByIndex(_dialogLaunchService.GetCurrentDialog());

			DialogDefinition startDialogDefinition = afterDialogTransitionMapping.DialogDefinition;

			if (startDialogDefinition != null)
			{
				_startDialogDefinition = startDialogDefinition;
			}

			_nextSceneAfterDialog = afterDialogTransitionMapping.NextSceneReference;

			if (_startDialogDefinition != null)
			{
				await PrewarmStartDialog();
			}
		}

		public void StartDialog()
		{
			if (_started)
				return;

			SubscribeToEvents();

			_started = true;
			_flowOrchestrator.StartSequence(_startDialogDefinition);
		}

		public void SetPause(bool isPaused)
		{
			_isPaused = isPaused;
		}

		public void OnAdvanceInput()
		{
			if (_started == false || _isPaused || _isSequenceFinished)
				return;

			_flowOrchestrator.Advance();
		}

		public void SkipSequence()
		{
			if (_isSequenceFinished)
				return;

			HandleSequenceEnd();
		}

		public void OnEvent(LanguageChangedSignal @event)
		{
			if (_started == false)
				return;

			_flowOrchestrator.ReloadCurrentSceneAsync().Forget();
		}

		private async UniTask PrewarmStartDialog()
		{
			var sceneAsset = await _dialogSceneLoader.LoadDialogSceneAsync(_startDialogDefinition);

			if (sceneAsset == null)
				return;

			await _modelBuilder.BuildModelAsync(sceneAsset);
		}

		private void HandleSequenceEnd()
		{
			if (_isSequenceFinished)
				return;

			_isSequenceFinished = true;

			UnsubscribeFromEvents();

			_flowOrchestrator.SkipSequence();

			_sceneLoaderService.LoadScene(_nextSceneAfterDialog, MinDisplayTime, DelayBeforeLoading);
			_sequenceEndCallaback?.Invoke();
		}

		private void SubscribeToEvents()
		{
			_pauseService.Register(this);
			_eventBus.Subscribe(this);
			_inputEventProvider.SubscribeKeyDown(KeyCode.Mouse0, OnAdvanceInput);
			_inputEventProvider.SubscribeKeyDown(KeyCode.Space, OnAdvanceInput);
			_flowOrchestrator.OnSequenceFinished += HandleSequenceEnd;
		}

		private void UnsubscribeFromEvents()
		{
			_pauseService.Unregister(this);
			_eventBus.Unsubscribe(this);
			_inputEventProvider.UnsubscribeKeyDown(KeyCode.Mouse0, OnAdvanceInput);
			_inputEventProvider.UnsubscribeKeyDown(KeyCode.Space, OnAdvanceInput);
			_flowOrchestrator.OnSequenceFinished -= HandleSequenceEnd;
		}
	}
}