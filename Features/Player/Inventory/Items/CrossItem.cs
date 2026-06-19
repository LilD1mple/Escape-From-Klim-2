using EFK2.Features.Combat;
using EFK2.Features.Combat.Projectiles.Factory.Interfaces;
using EFK2.Features.Combat.Weapons;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.Player.Buff.Stats.Interfaces;
using EFK2.Features.Player.Inputs;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Player.Inventory.View;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Inventory.Items
{
	[RequireComponent(typeof(InteractableItem))]
	public class CrossItem : HandItem, IPauseable
	{
		[SerializeField] private CrossAnimator _crossAnimator;
		[SerializeField] private AssetReferenceGameObject _crossProjectilePrefabReference;
		[SerializeField] private Transform _projectileSpawnPoint;

		private bool _isPaused = false;

		private InteractableItem _inventoryItemView;

		private PauseService _pauseService;

		private IInputEventProvider _inputEventProvider;
		private IWeapon _crossWeapon;

		[Inject]
		public void Construct(IInputEventProvider inputEventProvider, IProjectileSpawner projectileSpawner, IStatSystem statSystem, PauseService pauseService)
		{
			_inputEventProvider = inputEventProvider;
			_pauseService = pauseService;
			_crossWeapon = new CrossWeapon(projectileSpawner, statSystem, _crossAnimator, _crossProjectilePrefabReference, _projectileSpawnPoint);
		}

		public void SetPause(bool isPaused)
		{
			_isPaused = isPaused;
		}

		public override void OnItemPicked()
		{
			_inputEventProvider.SubscribeKeyDown(InputConstants.AttackKey, TryAttack);
			_pauseService.Register(this);

			_inventoryItemView.OnPickup();
		}

		public override void OnItemThrowed()
		{
			_inputEventProvider.UnsubscribeKeyDown(InputConstants.AttackKey, TryAttack);
			_pauseService.Unregister(this);

			_inventoryItemView.OnDrop();
		}

		protected override void OnStarted()
		{
			_inventoryItemView = GetComponent<InteractableItem>();
		}

		protected override void OnItemDestroyed()
		{
			_inputEventProvider.UnsubscribeKeyDown(InputConstants.AttackKey, TryAttack);
		}

		private void TryAttack()
		{
			if (_isPaused)
				return;

			_crossWeapon.Attack();
		}
	}
}
