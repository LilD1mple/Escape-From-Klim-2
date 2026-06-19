using EFK2.Core.Extensions;
using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.AI.Data.Behaviours.Waiting;
using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Definitions;
using EFK2.Features.AI.Data.Factories;
using EFK2.Features.AI.States;
using EFK2.Features.Difficulties.Data.Configurations.Enemies;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.AI.Data.Recipes
{
	[CreateAssetMenu(fileName = "StandardBossAI", menuName = "Game/AI/Standard Boss AI")]
	public class StandardBossAIRecipe : EnemyAIRecipe
	{
		[Header("Projectiles")]
		[SerializeField] private AssetReferenceGameObject _defaultProjectileReference;
		[SerializeField] private AssetReferenceGameObject _specialProjectileReference;

		[Header("Constants")]
		[SerializeField] private float _idleStateExecuteTime;
		[SerializeField] private float _attackStateExecuteTime;
		[SerializeField] private float _specialAttackStateExecuteTime;
		[SerializeField] private float _healStateExecuteTime;

		private float _specialDamage;

		public override void Configure(BaseEnemyConfig config, MonoBehaviour monoContext)
		{
			base.Configure(config, monoContext);

			if (config is BossConfig bossConfig)
			{
				_specialDamage = bossConfig.SpecialAttackDamage;
			}
		}

		public override AIRecipe Build(AIContext context, MonoBehaviour monoContext, (AnimationBehaviourFactory anim, MovementBehaviourFactory move, ConditionFactory cond, SpecialBehaviourFactory special) factories)
		{
			IAttackExecutor attackExecutor = monoContext.GetComponent<IAttackExecutor>();

			var idleWait = new DurationWaitBehaviour(_idleStateExecuteTime);
			var idleStateDef = new AIStateDefinition("Idle", new() { factories.anim.CreateAnimation("Idle"), idleWait });

			var chaseDistCond = factories.cond.CreateDistanceCondition(Comparison.LessThan, MaxAttackDistance);
			var chaseStateDef = new AIStateDefinition("Chase", new() { factories.anim.CreateBool("IsMove", true, true), factories.move.CreatePathAgentEnabler(), factories.move.CreateChase(RunSpeed) }, "Movement");

			var attackWait = new DurationWaitBehaviour(_attackStateExecuteTime);
			var attackStateDef = new AIStateDefinition("Attack", new() { factories.special.CreateChangeProjectileBehaviour(attackExecutor, _defaultProjectileReference, Damage), factories.anim.CreateAnimation("Attack"), attackWait, factories.anim.CreateTrigger("EndAttack") });

			var specialAttackWait = new DurationWaitBehaviour(_specialAttackStateExecuteTime);
			var specialAttackStateDef = new AIStateDefinition("SpecialAttack", new() { factories.special.CreateChangeProjectileBehaviour(attackExecutor, _specialProjectileReference, _specialDamage), factories.anim.CreateTrigger("SpecialAttack"), specialAttackWait });

			var healWait = new DurationWaitBehaviour(_healStateExecuteTime);
			var healStateDef = new AIStateDefinition("Heal", new() { factories.anim.CreateTrigger("Buff"), healWait });

			var deathStateDef = new AIStateDefinition("Death", new() { factories.anim.CreateTrigger("Die"), factories.special.CreateEventBehaviour(context.Get<Action>(AIContextKeys.EnemyDiedActionKey)) });

			var allStates = new List<AIStateDefinition> { idleStateDef, chaseStateDef, attackStateDef, specialAttackStateDef, healStateDef, deathStateDef };

			var allTransitions = new List<AITransitionDefinition>
			{
				new("Idle",       "Chase",          factories.cond.CreateTimeCondition(idleWait).IsMet),
				new("Chase",      "Attack",         chaseDistCond.IsMet),
				new("Attack",     "Idle_2",         factories.cond.CreateTimeCondition(attackWait).IsMet),
				new("Idle_2",     "Chase_2",        factories.cond.CreateTimeCondition(idleWait).IsMet),
				new("Chase_2",    "SpecialAttack",  chaseDistCond.IsMet),
				new("SpecialAttack", "Heal",        factories.cond.CreateTimeCondition(specialAttackWait).IsMet),
				new("Heal",       "Idle",           factories.cond.CreateTimeCondition(healWait).IsMet),
			};

			allStates.Add(new AIStateDefinition("Idle_2", ((CompositeState)idleStateDef.State)?.Behaviours));
			allStates.Add(new AIStateDefinition("Chase_2", ((CompositeState)chaseStateDef.State)?.Behaviours));

			var anyTransitions = new List<AITransitionDefinition>
			{
				new(from: null, to: "Death", factories.cond.CreateDeathCondition().IsMet)
			};

			return new AIRecipe(idleStateDef.State, allStates, allTransitions, anyTransitions);
		}
	}
}
