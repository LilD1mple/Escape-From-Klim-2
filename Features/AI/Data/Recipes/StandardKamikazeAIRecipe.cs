using EFK2.Core.Extensions;
using EFK2.Features.AI.Combat;
using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Definitions;
using EFK2.Features.AI.Data.Factories;
using EFK2.Features.Difficulties.Data.Configurations.Enemies;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.AI.Data.Recipes
{
	[CreateAssetMenu(fileName = "StandardKamikazeAI", menuName = "Game/AI/Standard Kamikaze AI")]
	public class StandardKamikazeAIRecipe : EnemyAIRecipe
	{
		public override void Configure(BaseEnemyConfig config, MonoBehaviour monoContext)
		{
			base.Configure(config, monoContext);

			IConfigurableAttackExecutor<KamikazeAttackData> configurableAttackExecutor = monoContext.GetComponent<IConfigurableAttackExecutor<KamikazeAttackData>>();
			configurableAttackExecutor.Configure(new KamikazeAttackData(Damage, MaxAttackDistance));
		}

		public override AIRecipe Build(AIContext context, MonoBehaviour monoContext, (AnimationBehaviourFactory anim, MovementBehaviourFactory move, ConditionFactory cond, SpecialBehaviourFactory special) factories)
		{
			IAttackExecutor attackExecutor = monoContext.GetComponent<IAttackExecutor>();

			var chaseStateDef = new AIStateDefinition("Chase", new() { factories.move.CreatePathAgentEnabler(), factories.move.CreateChase(RunSpeed) }, "Movement");

			var destructionStateDef = new AIStateDefinition("Self-distruction", new()
			{
				factories.anim.CreateTrigger("Self-distruction"),
				factories.special.CreateExplosionBehaviour(attackExecutor),
				factories.special.CreateEventBehaviour(context.Get<Action>(AIContextKeys.EnemyDiedActionKey))
			});

			var allStates = new List<AIStateDefinition> { chaseStateDef, destructionStateDef };

			var allTransitions = new List<AITransitionDefinition>();

			var anyTransitions = new List<AITransitionDefinition>
			{
				new(from: null, to: "Self-distruction", () => factories.cond.CreateDistanceCondition(Comparison.LessThan, MaxAttackDistance).IsMet() || factories.cond.CreateDeathCondition().IsMet())
			};

			return new AIRecipe(chaseStateDef.State, allStates, allTransitions, anyTransitions);
		}
	}
}
