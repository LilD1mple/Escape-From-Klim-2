using Cysharp.Threading.Tasks;
using EFK2.Core;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Extensions;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Audio.Player.Footstep;
using EFK2.Features.Audio.Player.Footstep.Interfaces;
using EFK2.Features.Audio.Player.SFX.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.Player.Abilities;
using EFK2.Features.Player.Inputs;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Player.Inputs.Mouse.Interfaces;
using EFK2.Features.Player.Interact;
using EFK2.Features.Player.Inventory.ItemMovement.Interfaces;
using EFK2.Features.Player.PlayerData;
using EFK2.Features.Player.Provider.Audio.Interfaces;
using EFK2.Features.Player.Provider.Configuration.Interfaces;
using EFK2.Features.Player.Stamina;
using EFK2.Features.Player.Stamina.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player
{
	[SelectionBase]
	public class PlayerFacade : Unit, IAsyncInitializable, IPauseable, IEventReceiver<PlayerDiedSignal>, IHandAnimationDataProvider
	{
		[Header("Components")]
		[SerializeField] private Camera _mainCamera;
		[SerializeField] private CharacterController _characterController;
		[SerializeField] private Transform _cameraHolder;

		[Header("Configuration")]
		[SerializeField] private AssetReferenceT<PlayerConfiguration> _playerConfigurationReference;

		private bool _playerDied = false;
		private bool _isFinallyInitialized = false;

		private float _startHeight;
		private float _startFrequency;
		private float _startFieldOfView;

		private Vector3 _startPosition;
		private Vector3 _startCameraPosition;

		private PlayerConfiguration _playerConfiguration;

		private PlayerAbilitiesDataProvider _abilitiesDataProvider;

		private PauseService _pauseService;
		private EventBus _eventBus;

		private IKeyboardInputService _keyboardInputService;
		private IInputEventProvider _inputInputEventProvider;
		private IMouseInputService _mouseInputService;

		private IPlayerAudioLoader _playerAudioLoader;
		private IPlayerAudioReleaser _playerAudioReleaser;

		private ISFXPlayer _sFXPlayer;
		private IRaycastService _raycastService;
		private IStaminaService _staminaService;
		private IFootstepSoundsPlayer _footstepSoundsPlayer;

		private IPlayerConfigurationLoader _configurationLoader;
		private IPlayerConfigurationReleaser _configurationReleaser;

		private readonly UniqueId _uniqueId = new();
		private readonly List<IPlayerAbility> _abilities = new();
		private readonly List<AudioClip> _footStepClips = new();

		public Vector2 MoveInput => _keyboardInputService.GetMoveInput();
		public Vector2 MouseInput => new Vector2(_mouseInputService.GetMouseLookX(), _mouseInputService.GetMouseLookY());
		public Vector3 Velocity => _characterController.velocity;
		public bool IsGrounded => _characterController.isGrounded;
		public bool IsRunning => _abilitiesDataProvider.IsRunKeyPressed;

		public bool IsPaused { get; private set; }

		public UniqueId Id => _uniqueId;

		[Inject]
		public void Construct(
			PauseService pauseService, EventBus eventBus, IPlayerConfigurationLoader playerConfigurationLoader,
			IPlayerConfigurationReleaser playerConfigurationReleaser, IPlayerAudioLoader playerAudioLoader, ISFXPlayer sFXPlayer,
			IPlayerAudioReleaser playerAudioReleaser, IKeyboardInputService keyboardInputService, IMouseInputService mouseInput,
			IInputEventProvider inputEventProvider)
		{
			_pauseService = pauseService;
			_inputInputEventProvider = inputEventProvider;
			_eventBus = eventBus;
			_sFXPlayer = sFXPlayer;
			_keyboardInputService = keyboardInputService;
			_mouseInputService = mouseInput;
			_playerAudioLoader = playerAudioLoader;
			_playerAudioReleaser = playerAudioReleaser;
			_configurationLoader = playerConfigurationLoader;
			_configurationReleaser = playerConfigurationReleaser;
		}

		private void OnEnable()
		{
			_eventBus.Subscribe(this);

			_pauseService.Register(this);

			SubscribeInputListeners();
		}

		private void OnDisable()
		{
			_eventBus.Unsubscribe(this);

			_pauseService.Unregister(this);

			UnsubscribeInputListeners();
		}

		private void OnDestroy()
		{
			_configurationReleaser.ReleaseCurrentConfiguration();

			_playerAudioReleaser.ReleaseAllAudios();

			_footStepClips.Clear();
		}

		private void Update()
		{
			if (IsPaused || _playerDied || _isFinallyInitialized == false)
				return;

			UpdatePlayerLoop();
		}

		public async UniTask InitializeAsync()
		{
			await LoadPlayerConfiguration();

			await LoadFootStepClips();

			OnInitializationComplete();
		}

		public void SetPause(bool isPaused)
		{
			IsPaused = isPaused;
		}

		public void OnEvent(PlayerDiedSignal @event)
		{
			_playerDied = true;
		}

		private async UniTask LoadPlayerConfiguration()
		{
			if (_playerConfigurationReference.CheckAssetReferenceForNotNull() == false)
			{
				Debug.LogError($"[{nameof(PlayerFacade)}] Невозможно загрузить конфигурацию игрока по недействительному ключу.");
				return;
			}

			_playerConfiguration = await _configurationLoader.LoadConfigurationAsync(_playerConfigurationReference);
		}

		private async UniTask LoadFootStepClips()
		{
			for (int i = 0; i < _playerConfiguration.FootStepClipReferences.Count; i++)
			{
				AudioClip loadedClip = await _playerAudioLoader.LoadAudioAsync(_playerConfiguration.FootStepClipReferences[i]);

				_footStepClips.Add(loadedClip);
			}
		}

		private void OnInitializationComplete()
		{
			GetComponents();

			ReadStartValues();

			CreateServices();

			InstallAbilities();

			_isFinallyInitialized = true;
		}

		private void SubscribeInputListeners()
		{
			_inputInputEventProvider.SubscribeKeyDown(InputConstants.RunKey, () => _abilitiesDataProvider.SetRunKeyPressed(true));
			_inputInputEventProvider.SubscribeKeyUp(InputConstants.RunKey, () => _abilitiesDataProvider.SetRunKeyPressed(false));

			_inputInputEventProvider.SubscribeKeyDown(InputConstants.JumpKey, () => _abilitiesDataProvider.SetJumpKeyPressed(true));
			_inputInputEventProvider.SubscribeKeyUp(InputConstants.JumpKey, () => _abilitiesDataProvider.SetJumpKeyPressed(false));

			_inputInputEventProvider.SubscribeKeyDown(InputConstants.CrouchKey, () => _abilitiesDataProvider.SetCrouchKeyPressed(true));
			_inputInputEventProvider.SubscribeKeyUp(InputConstants.CrouchKey, () => _abilitiesDataProvider.SetCrouchKeyPressed(false));

			_inputInputEventProvider.SubscribeKeyDown(InputConstants.InteractKey, () => _abilitiesDataProvider.SetInteractKeyPressed(true));
			_inputInputEventProvider.SubscribeKeyUp(InputConstants.InteractKey, () => _abilitiesDataProvider.SetInteractKeyPressed(false));
		}

		private void UnsubscribeInputListeners()
		{
			_inputInputEventProvider.UnsubscribeKeyDown(InputConstants.RunKey, () => _abilitiesDataProvider.SetRunKeyPressed(true));
			_inputInputEventProvider.UnsubscribeKeyUp(InputConstants.RunKey, () => _abilitiesDataProvider.SetRunKeyPressed(false));

			_inputInputEventProvider.UnsubscribeKeyDown(InputConstants.JumpKey, () => _abilitiesDataProvider.SetJumpKeyPressed(true));
			_inputInputEventProvider.UnsubscribeKeyUp(InputConstants.JumpKey, () => _abilitiesDataProvider.SetJumpKeyPressed(false));

			_inputInputEventProvider.UnsubscribeKeyDown(InputConstants.CrouchKey, () => _abilitiesDataProvider.SetCrouchKeyPressed(true));
			_inputInputEventProvider.UnsubscribeKeyUp(InputConstants.CrouchKey, () => _abilitiesDataProvider.SetCrouchKeyPressed(false));

			_inputInputEventProvider.UnsubscribeKeyDown(InputConstants.InteractKey, () => _abilitiesDataProvider.SetInteractKeyPressed(true));
			_inputInputEventProvider.UnsubscribeKeyUp(InputConstants.InteractKey, () => _abilitiesDataProvider.SetInteractKeyPressed(false));
		}

		private void UpdatePlayerLoop()
		{
			for (int i = 0; i < _abilities.Count; i++)
			{
				_abilities[i].Execute(Time.deltaTime);
			}
		}

		private void InstallAbilities()
		{
			_abilities.Add(new PlayerLookAbility(
				transform, _mainCamera, _mouseInputService, _playerConfiguration.MinRotateY, _playerConfiguration.MaxRotateY));

			_abilities.Add(new PlayerMovementAbility(_characterController, transform, _abilitiesDataProvider, _abilitiesDataProvider, _abilitiesDataProvider,
				_abilitiesDataProvider, _footstepSoundsPlayer, _keyboardInputService, _playerConfiguration.RunEnabled,
				_playerConfiguration.JumpEnabled, _playerConfiguration.FootStepSoundsEnabled, _playerConfiguration.RunSpeed,
				_playerConfiguration.PlayerWalkSpeed, _playerConfiguration.CrouchSpeed, _playerConfiguration.JumpSpeed,
				_playerConfiguration.GravityDownForce, _playerConfiguration.MinMoveFootStepMagnitude));

			_abilities.Add(new PlayerCrouchAbility(_cameraHolder, _characterController, _abilitiesDataProvider, _abilitiesDataProvider, _startCameraPosition,
				_playerConfiguration.CrouchEnabled, _playerConfiguration.CrouchHeight, _startHeight,
				_playerConfiguration.CrouchTransitionSpeed));

			_abilities.Add(new PlayerStaminaAbility(
				_staminaService, _abilitiesDataProvider, _abilitiesDataProvider, _playerConfiguration.StaminaEnabled));

			_abilities.Add(new PlayerDynamicFovKickAbility(_mainCamera, _abilitiesDataProvider, _abilitiesDataProvider, _abilitiesDataProvider,
				_playerConfiguration.RunEnabled, _playerConfiguration.FovKickEnabled, _playerConfiguration.FovKickfrequency,
				_startFrequency, _startFieldOfView, _playerConfiguration.FieldOfView, _playerConfiguration.FovKickSpeed));

			_abilities.Add(new PlayerInteractAbility(_raycastService, _abilitiesDataProvider, _playerConfiguration.InteractEnabled));

			_abilities.Add(new PlayerHeadbobAbility(_mainCamera, _characterController, _abilitiesDataProvider, _startPosition,
				_playerConfiguration.HeadBobEnabled, _playerConfiguration.Amplitude, _playerConfiguration.ToggleSpeed,
				_playerConfiguration.BackSpeed));
		}

		private void ReadStartValues()
		{
			_startHeight = _characterController.height;

			_startFrequency = _playerConfiguration.Frequency;

			_startFieldOfView = _mainCamera.fieldOfView;

			_startPosition = _mainCamera.transform.localPosition;

			_startCameraPosition = _cameraHolder.transform.localPosition;
		}

		private void GetComponents()
		{
			_characterController = GetComponent<CharacterController>();

			if (_playerConfiguration.InteractEnabled)
				_raycastService = GetComponent<RaycastService>();
		}

		private void CreateServices()
		{
			_abilitiesDataProvider = new PlayerAbilitiesDataProvider(_startHeight);

			_footstepSoundsPlayer = new FootstepSoundsPlayer(_sFXPlayer, transform, _footStepClips,
				() => _abilitiesDataProvider.IsRunKeyPressed && _abilitiesDataProvider.CanPlayerRun,
				_playerConfiguration.RandomPitchSoundEnabled, _playerConfiguration.RandomPitchRange.x,
				_playerConfiguration.RandomPitchRange.y, _playerConfiguration.DelayFootStepSoundsOnRun,
				_playerConfiguration.FootStepSoundsDelay);

			_staminaService = new StaminaService(
				_eventBus, _abilitiesDataProvider, _abilitiesDataProvider, _playerConfiguration.StaminaCount,
				_playerConfiguration.StaminaCost, _playerConfiguration.RegenerationConst,
				_playerConfiguration.StaminaDelayRegeneration);
		}
	}
}