using EFK2.Core.Extensions;
using EFK2.Features.Player.Healthing.Interfaces;
using NaughtyAttributes;
using System;
using UnityEngine;

namespace EFK2.Features.Player.Healthing
{
	public class Health : MonoBehaviour, IHealable
	{
		[Header("Health Settings")]
		[SerializeField, Min(0f)] private float _maxHealth = 10f;
		[field: SerializeField] public bool Invincible { get; set; } = false;

		[Header("Armor")]
		[SerializeField] private bool _enableArmor = false;
		[SerializeField, Min(0f), ShowIf(nameof(_enableArmor))] private float _maxArmor = 50f;

		private bool _isDead = false;

		public event Action<float, float> HealthDamaged;
		public event Action<float, float> ArmorDamaged;
		public event Action<float, float> Healed;
		public event Action Died;

		public float CurrentHealth { get; private set; }
		public float CurrentArmor { get; private set; }

		public float MaxHealth => _maxHealth;
		public float MaxArmor => _maxArmor;
		public bool IsDead => _isDead;

		private void Start()
		{
			CurrentHealth = _maxHealth;
		}

		public void Ressurect()
		{
			if (_isDead == false)
				return;

			_isDead = false;

			CurrentArmor = _maxArmor;

			CurrentHealth = _maxHealth;
		}

		public void SetMaxHealth(float maxHealth)
		{
			if (maxHealth <= 0f)
				throw new ArgumentOutOfRangeException(nameof(maxHealth));

			_maxHealth = maxHealth;

			CurrentHealth = _maxHealth;
		}

		public void Heal(float healAmount)
		{
			if (healAmount < 0)
				throw new ArgumentOutOfRangeException(nameof(healAmount));

			float healthBefore = CurrentHealth;
			CurrentHealth += healAmount;
			CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, _maxHealth);

			float trueHealAmount = CurrentHealth - healthBefore;

			if (trueHealAmount > 0f)
			{
				Healed?.Invoke(CurrentHealth, MaxHealth);
			}
		}

		public void TakeDamage(float damage)
		{
			if (damage < 0)
				throw new ArgumentOutOfRangeException(nameof(damage));

			if (Invincible)
				return;

			(_enableArmor && CurrentArmor > 0f).CompareByTernaryOperation(() => ArmorDamage(damage), () => HeatlhDamage(damage));
		}

		public void Kill()
		{
			CurrentArmor = CurrentHealth = 0f;

			HandleDeath();
		}

		private void HeatlhDamage(float damage)
		{
			float healthBefore = CurrentHealth;
			CurrentHealth -= damage;
			CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, _maxHealth);

			float trueDamageAmount = healthBefore - CurrentHealth;

			if (trueDamageAmount > 0f)
			{
				HealthDamaged?.Invoke(CurrentHealth, MaxHealth);
			}

			HandleDeath();
		}

		private void ArmorDamage(float damage)
		{
			float armorBefore = CurrentArmor;
			CurrentArmor -= damage;
			CurrentArmor = Mathf.Clamp(CurrentArmor, 0f, _maxArmor);

			float trueDamageAmount = armorBefore - CurrentArmor;

			if (trueDamageAmount > 0f)
			{
				ArmorDamaged?.Invoke(CurrentArmor, MaxArmor);
			}
		}

		private void HandleDeath()
		{
			if (_isDead)
				return;

			if (CurrentHealth <= 0f)
			{
				_isDead = true;
				Died?.Invoke();
			}
		}
	}
}