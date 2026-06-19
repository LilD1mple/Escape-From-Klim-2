using Cysharp.Threading.Tasks;
using EFK2.Features.Combat.Spells.Caster;
using EFK2.Features.Combat.Spells.Caster.Interfaces;
using EFK2.Features.Combat.Spells.Charger;
using EFK2.Features.Combat.Spells.Charger.Interfaces;
using EFK2.Features.Difficulties.Data.Configurations;
using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.GameFlow.Start;
using EFK2.Features.GameFlow.Start.Interfaces;
using EFK2.Features.Player.Aim;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Combat.Spells
{
	public class SpellPresenter : MonoBehaviour, IPauseable, IStartable
	{
		[Header("Magic Spell Prefab")]
		[SerializeField] private AssetReferenceGameObject _magicSpellPrefabReference;

		[Header("Spawn Pivot")]
		[SerializeField] private Transform _attackPoint;

		[Header("Settings")]
		[SerializeField] private string _spellName;
		[SerializeField] private string _activateKey;
		[SerializeField, Min(1f)] private float _prefabLifeTime;

		private bool _isPaused = false;
		private bool _isGameStarted = false;
		private bool _isCasting = false;

		private float _spellDamage;

		private SpellState _currentState = SpellState.Idle;

		private PauseService _pauseService;
		private StartableService _startableService;

		private IAimService _aimService;
		private IInputEventProvider _inputEventProvider;

		private ISpellChargeService _spellCharge;
		private ISpellCaster _caster;

		public event Action<float> ChargePercentageChange;
		public event Action<bool> CasCastChange;

		private void Update()
		{
			if (_isPaused || _isGameStarted == false)
				return;

			_spellCharge.Tick(Time.deltaTime);
		}

		[Inject]
		public void Construct(IPoolObjectSpawner poolObjectSpawner, IAimService aimService, IInputEventProvider inputEventProvider, IDifficultService difficultService, PauseService pauseService, StartableService startableService)
		{
			_pauseService = pauseService;
			_startableService = startableService;
			_inputEventProvider = inputEventProvider;
			_aimService = aimService;
			_spellCharge = new SpellChargeService();
			_caster = new SpellCaster(poolObjectSpawner, _magicSpellPrefabReference, _attackPoint);

			LoadConfig(difficultService.DifficultConfiguration.GetSpellConfigByName(_spellName));
		}

		public void Activate()
		{
			_startableService.Register(this);
			_pauseService.Register(this);

			_spellCharge.CanCastChange += OnCastChanged;
			_spellCharge.ChargePercentageChange += OnChargePercentageChanged;

			_inputEventProvider.SubscribeKeyDown(_activateKey, OnActivateInput);
		}

		public void Deactivate()
		{
			_startableService.Unregister(this);
			_pauseService.Unregister(this);

			_spellCharge.CanCastChange -= OnCastChanged;
			_spellCharge.ChargePercentageChange -= OnChargePercentageChanged;

			_inputEventProvider.UnsubscribeKeyDown(_activateKey, OnActivateInput);
		}

		public void LoadConfig(BaseSpellConfig spellConfig)
		{
			_spellCharge.Configure(spellConfig.RegenerationTime);
			_spellDamage = spellConfig.Damage;
		}

		public void SetPause(bool isPaused)
		{
			_isPaused = isPaused;
		}

		public void StartGame()
		{
			_isGameStarted = true;
		}

		private void OnActivateInput()
		{
			if (_isPaused || _isGameStarted == false || _isCasting)
				return;

			switch (_currentState)
			{
				case SpellState.Idle:
					if (_spellCharge.CanCast)
					{
						EnterAimingState();
					}
					break;

				case SpellState.Aiming:
					ExecuteCast();
					break;
			}
		}

		private void OnCastChanged(bool value) => CasCastChange?.Invoke(value);

		private void OnChargePercentageChanged(float percentage) => ChargePercentageChange?.Invoke(percentage);

		private void EnterAimingState()
		{
			_currentState = SpellState.Aiming;
			_aimService.SetTargetAim(AimType.TargetMarker);
		}

		private void ExitAimingState()
		{
			_currentState = SpellState.Idle;
			_aimService.SetTargetAim(AimType.Crosshair);
		}

		private void ExecuteCast()
		{
			CastInternalAsync().Forget();
		}

		private async UniTaskVoid CastInternalAsync()
		{
			_isCasting = true;

			ExitAimingState();

			await _caster.CastAsync(_spellDamage);

			_spellCharge.ConsumeCharge();

			_isCasting = false;
		}
	}

	internal enum SpellState
	{
		Idle,
		Aiming
	}
}