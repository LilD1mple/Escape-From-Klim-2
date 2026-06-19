using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Player.Collectables.Items;
using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Healthing;
using EFK2.Features.UI.HUD.ScreenEffect.Data;
using EFK2.Features.UI.HUD.ScreenEffect.Interfaces;
using EFK2.Features.UI.HUD.ScreenEffect.Provider.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.UI.HUD.ScreenEffect
{
	public sealed class PlayerEffectListener : IAsyncInitializable, IInitializable, IDisposable, IEventReceiver<CollectableItemDespawnedSignal>
	{
		private ScreenSpaceEffectDefinition _damageEffect;
		private ScreenSpaceEffectDefinition _healEffect;
		private ScreenSpaceEffectDefinition _speedBuffEffect;

		private readonly AssetReferenceT<ScreenSpaceEffectDefinition> _damageEffectReference;
		private readonly AssetReferenceT<ScreenSpaceEffectDefinition> _healEffectReference;
		private readonly AssetReferenceT<ScreenSpaceEffectDefinition> _speedBuffEffectReference;

		private readonly Health _playerHealth;

		private readonly UniqueId _uniqueId = new();
		private readonly EventBus _eventBus;

		private readonly IScreenSpaceEffectPlayer _effectPlayer;

		private readonly IScreenSpaceEffectLoader _screenSpaceEffectLoader;
		private readonly IScreenSpaceEffectReleaser _screenSpaceEffectReleaser;

		[Inject]
		public PlayerEffectListener(IScreenSpaceEffectPlayer effectPlayer, IScreenSpaceEffectLoader screenSpaceEffectLoader, IScreenSpaceEffectReleaser screenSpaceEffectReleaser, IPlayerContainer playerContainer, EventBus eventBus, AssetReferenceT<ScreenSpaceEffectDefinition> damageEffectRef, AssetReferenceT<ScreenSpaceEffectDefinition> healEffectRef, AssetReferenceT<ScreenSpaceEffectDefinition> speedBuffEffectRef)
		{
			_effectPlayer = effectPlayer;
			_screenSpaceEffectLoader = screenSpaceEffectLoader;
			_screenSpaceEffectReleaser = screenSpaceEffectReleaser;
			_eventBus = eventBus;
			_damageEffectReference = damageEffectRef;
			_healEffectReference = healEffectRef;
			_speedBuffEffectReference = speedBuffEffectRef;
			_playerHealth = playerContainer.Health;
		}

		public UniqueId Id => _uniqueId;

		public async UniTask InitializeAsync()
		{
			await UniTask.WhenAll(
				PreloadEffectAsync(_healEffectReference, effect => _healEffect = effect),
				PreloadEffectAsync(_damageEffectReference, effect => _damageEffect = effect),
				PreloadEffectAsync(_speedBuffEffectReference, effect => _speedBuffEffect = effect)
			);
		}

		public void Initialize()
		{
			_playerHealth.HealthDamaged += OnPlayerHealthDamaged;
			_eventBus.Subscribe(this);
		}

		public void Dispose()
		{
			_eventBus.Unsubscribe(this);
			_playerHealth.HealthDamaged -= OnPlayerHealthDamaged;

			_screenSpaceEffectReleaser.ReleaseAllEffects();
		}

		public void OnEvent(CollectableItemDespawnedSignal @event)
		{
			if (@event.CollectableItem is SpeedBuffCollectableItem)
			{
				_effectPlayer.PlayEffect(_speedBuffEffect);
			}
			if (@event.CollectableItem is HealCollectableItem)
			{
				_effectPlayer.PlayEffect(_healEffect);
			}
		}

		private void OnPlayerHealthDamaged(float currentHealth, float maxHealth)
		{
			_effectPlayer.PlayEffect(_damageEffect);
		}

		private async UniTask PreloadEffectAsync(AssetReferenceT<ScreenSpaceEffectDefinition> effectReference, Action<ScreenSpaceEffectDefinition> onLoaded)
		{
			var effect = await _screenSpaceEffectLoader.LoadScreenEffectAsync(effectReference);

			if (effect != null)
			{
				onLoaded(effect);
			}
		}
	}
}
