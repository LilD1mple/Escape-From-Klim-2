using EFK2.Features.AI.ContextStateMachine;
using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Definitions;
using EFK2.Features.AI.Data.Factories;
using EFK2.Features.Difficulties.Data.Configurations.Enemies;
using EFK2.Features.Player.Healthing;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.AI.Data.Recipes
{
	public abstract class EnemyAIRecipe : ScriptableObject
	{
		private float _damage;
		private float _runSpeed;
		private float _maxAttackDistance;

		public float Damage => _damage;
		public float RunSpeed => _runSpeed;
		public float MaxAttackDistance => _maxAttackDistance;

		public virtual void Configure(BaseEnemyConfig config, MonoBehaviour monoContext)
		{
			Health health = monoContext.GetComponent<Health>();

			SetDamage(config.Damage);
			SetAttackDistance(config.MaxAttackDistance);
			SetRunSpeed(config.MovementSpeed);
			SetEnemyMaxHealth(health, config.MaxEnemyHealth);
		}

		private void SetDamage(float damage)
		{
			if (damage <= 0f)
				throw new ArgumentOutOfRangeException(nameof(damage));

			_damage = damage;
		}

		private void SetRunSpeed(float speed)
		{
			if (speed <= 0f)
				throw new ArgumentOutOfRangeException(nameof(speed));

			_runSpeed = speed;
		}

		private void SetAttackDistance(float distance)
		{
			if (distance <= 0f)
				throw new ArgumentOutOfRangeException(nameof(distance));

			_maxAttackDistance = distance;
		}

		private void SetEnemyMaxHealth(Health health, float maxHealth)
		{
			if (maxHealth <= 0f)
				throw new ArgumentOutOfRangeException(nameof(maxHealth));

			health.SetMaxHealth(maxHealth);
		}

		public abstract AIRecipe Build(AIContext context, MonoBehaviour monoContext, (AnimationBehaviourFactory anim, MovementBehaviourFactory move, ConditionFactory cond, SpecialBehaviourFactory special) factories);
	}

	public sealed class AIRecipe
	{
		public AIRecipe(State initialState, List<AIStateDefinition> states, List<AITransitionDefinition> transitions, List<AITransitionDefinition> anyTransitions)
		{
			InitialState = initialState;
			States = states;
			Transitions = transitions;
			AnyTransitions = anyTransitions;
		}

		public State InitialState { get; }
		public List<AIStateDefinition> States { get; }
		public List<AITransitionDefinition> Transitions { get; }
		public List<AITransitionDefinition> AnyTransitions { get; }
	}
}
