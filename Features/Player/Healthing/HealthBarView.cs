using Cysharp.Threading.Tasks;
using DG.Tweening;
using EFK2.Core.Events;
using EFK2.Features.Player.Container.Interfaces;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.Player.Healthing
{
	public class HealthBarView : MonoBehaviour
	{
		[Header("UI")]
		[SerializeField] private Image _healthBar;
		[SerializeField] private Image _damageAmount;
		[SerializeField] private TMP_Text _healthAmountText;

		[Header("Settings")]
		[SerializeField] private float _duration;

		private Health _playerHealth;

		private readonly UniqueId _uniqueId = new();

		private const float WaitDelay = 0.3f;

		public UniqueId Id => _uniqueId;

		private void OnEnable()
		{
			_playerHealth.HealthDamaged += OnPlayerHealthDamaged;
			_playerHealth.Healed += OnPlayerHealed;
		}

		private void OnDisable()
		{
			_playerHealth.HealthDamaged -= OnPlayerHealthDamaged;
			_playerHealth.Healed -= OnPlayerHealed;
		}

		private void Start()
		{
			OnPlayerHealthDamaged(_playerHealth.CurrentHealth, _playerHealth.MaxHealth);
		}

		[Inject]
		public void Construct(IPlayerContainer playerContainer)
		{
			_playerHealth = playerContainer.Health;
		}

		private void OnPlayerHealthDamaged(float currentHealth, float maxHealth)
		{
			PlayDamageAnimation(ViewCurrentHealthRatio(ref currentHealth, ref maxHealth)).Forget();
		}

		private void OnPlayerHealed(float currentHealth, float maxHealth)
		{
			PlayHealAnimation(ViewCurrentHealthRatio(ref currentHealth, ref maxHealth));
		}

		private float ViewCurrentHealthRatio(ref float currentHealth, ref float maxHealth)
		{
			float currentHealthRatio = Mathf.InverseLerp(0f, maxHealth, currentHealth);

			ViewHealth(ref currentHealth, ref maxHealth);

			return currentHealthRatio;
		}

		private void ViewHealth(ref float currentHealth, ref float maxHealth)
		{
			_healthAmountText.text = $"{currentHealth}/{maxHealth}";
		}

		private async UniTaskVoid PlayDamageAnimation(float currentHealthRatio)
		{
			await _healthBar.DOFillAmount(currentHealthRatio, _duration / 2);

			await UniTask.Delay(TimeSpan.FromSeconds(WaitDelay));

			await _damageAmount.DOFillAmount(currentHealthRatio, _duration);
		}

		private void PlayHealAnimation(float currentHealthRatio)
		{
			_healthBar.DOFillAmount(currentHealthRatio, _duration);

			_damageAmount.DOFillAmount(currentHealthRatio, _duration);
		}
	}
}