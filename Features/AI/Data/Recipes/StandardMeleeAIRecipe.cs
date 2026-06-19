using EFK2.Core.Extensions;
using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.AI.Data.Behaviours.Waiting;
using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Definitions;
using EFK2.Features.AI.Data.Factories;
using EFK2.Features.Difficulties.Data.Configurations.Enemies;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.AI.Data.Recipes
{
	[CreateAssetMenu(fileName = "StandardMeleeAI", menuName = "Game/AI/Standard Melee AI")]
	public class StandardMeleeAIRecipe : EnemyAIRecipe
	{
		public override void Configure(BaseEnemyConfig config, MonoBehaviour monoContext)
		{
			base.Configure(config, monoContext);

			IConfigurableAttackExecutor<float> configurableAttackExecutor = monoContext.GetComponent<IConfigurableAttackExecutor<float>>();
			configurableAttackExecutor.Configure(Damage);
		}

		public override AIRecipe Build(AIContext context, MonoBehaviour monoContext, (AnimationBehaviourFactory anim, MovementBehaviourFactory move, ConditionFactory cond, SpecialBehaviourFactory special) factories)
		{
			var awakeWait = new AnimationWaitBehaviour(context.Get<Animator>(AIContextKeys.AnimatorKey), "Awake");

			var awakeState = new AIStateDefinition("Awake", new() { factories.anim.CreateTrigger("Awake"), awakeWait });

			var idleState = new AIStateDefinition("Idle", new() { factories.anim.CreateTrigger("Idle") });

			var chaseState = new AIStateDefinition("Chase", new() { factories.move.CreatePathAgentEnabler(), factories.move.CreateChase(RunSpeed) }, "Movement");

			var attackState = new AIStateDefinition("Attack", new() { factories.anim.CreateBool("Attack", true, false), factories.move.CreateRotation() });

			var deathState = new AIStateDefinition("Death", new() { factories.anim.CreateTrigger("Die"), factories.special.CreateEventBehaviour(context.Get<Action>(AIContextKeys.EnemyDiedActionKey)) });

			var allStates = new List<AIStateDefinition> { awakeState, idleState, chaseState, attackState, deathState };

			var allTransitions = new List<AITransitionDefinition>
			{
				new("Awake", "Chase", factories.cond.CreateTimeCondition(awakeWait).IsMet),
				new("Chase", "Attack", factories.cond.CreateDistanceCondition(Comparison.LessThan, MaxAttackDistance).IsMet),
				new("Attack", "Chase", factories.cond.CreateDistanceCondition(Comparison.GreaterThan, MaxAttackDistance).IsMet)
			};

			var anyTransitions = new List<AITransitionDefinition>
			{
				new(from: null, to: "Death", factories.cond.CreateDeathCondition().IsMet)
			};

			return new AIRecipe(awakeState.State, allStates, allTransitions, anyTransitions);
		}
	}
}
