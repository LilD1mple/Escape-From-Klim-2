using Cysharp.Threading.Tasks;
using DG.Tweening;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.UI.HUD
{
	public class DeathAnimation : MonoBehaviour, IEventReceiver<PlayerDiedSignal>
	{
		[Header("Source")]
		[SerializeField] private Image _sourceImage;

		[Header("Common")]
		[SerializeField] private float _animationDuration;

		[Header("Events")]
		[SerializeField] private UnityEvent _gameOver;

		private EventBus _eventBus;

		private readonly UniqueId _uniqueId = new();

		private const float ShowedDeathImageAlpha = 1f;
		private const float WaitDelay = 1f;

		public UniqueId Id => _uniqueId;

		private void OnEnable()
		{
			_eventBus.Subscribe(this);
		}

		private void OnDisable()
		{
			_eventBus.Unsubscribe(this);
		}

		[Inject]
		public void Construct(EventBus eventBus)
		{
			_eventBus = eventBus;
		}

		public void OnEvent(PlayerDiedSignal @event)
		{
			ShowDeathAnimation().Forget();

			_gameOver?.Invoke();
		}

		private async UniTaskVoid ShowDeathAnimation()
		{
			await _sourceImage.DOFade(ShowedDeathImageAlpha, _animationDuration);

			await UniTask.Delay(TimeSpan.FromSeconds(WaitDelay));
		}
	}
}