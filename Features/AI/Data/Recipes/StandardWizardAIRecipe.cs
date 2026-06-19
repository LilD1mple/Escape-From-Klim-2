using EFK2.Core.Extensions;
using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.AI.Data.Behaviours;
using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Definitions;
using EFK2.Features.AI.Data.Factories;
using EFK2.Features.Difficulties.Data.Configurations.Enemies;
using EFK2.Features.Spawning;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.AI.Data.Recipes
{
	[CreateAssetMenu(fileName = "StandardWizardAI", menuName = "Game/AI/Standard Wizard AI")]
	public class StandardWizardAIRecipe : EnemyAIRecipe
	{
		[SerializeField] private bool _isInvicible = false;
		[SerializeField] private AssetReferenceGameObject _projectileReference;
		[SerializeField] private LayerMask _raycastMask;

		public override void Configure(BaseEnemyConfig config, MonoBehaviour monoContext)
		{
			base.Configure(config, monoContext);

			IConfigurableAttackExecutor<EnemyProjectileAttackData> configurableAttackExecutor = monoContext.GetComponent<IConfigurableAttackExecutor<EnemyProjectileAttackData>>();
			configurableAttackExecutor.Configure(new EnemyProjectileAttackData(_projectileReference, Damage));
		}

		public override AIRecipe Build(AIContext context, MonoBehaviour monoContext, (AnimationBehaviourFactory anim, MovementBehaviourFactory move, ConditionFactory cond, SpecialBehaviourFactory special) factories)
		{
			var idleStateDef = new AIStateDefinition("Idle", new() { factories.anim.CreateTrigger("Idle") });

			var chaseStateBehaviours = new List<AIBehaviour>
			{
				factories.move.CreatePathAgentEnabler(),
				factories.move.CreateChase(RunSpeed)
			};

			if (_isInvicible)
			{
				chaseStateBehaviours.Add(factories.special.CreateInvincible());
				chaseStateBehaviours.Add(factories.special.CreateActionCallBehaviour("ShieldActivator", "ShieldDeactivator"));
			}

			var chaseStateDef = new AIStateDefinition("Chase", chaseStateBehaviours, "Movement");

			var attackStateDef = new AIStateDefinition("Attack", new() { factories.anim.CreateBool("Attack", true, false), factories.move.CreateRotation() });

			var deathStateDef = new AIStateDefinition("Death", new() { factories.anim.CreateTrigger("Die"), factories.special.CreateEventBehaviour(context.Get<Action>(AIContextKeys.EnemyDiedActionKey)) });

			var allStates = new List<AIStateDefinition> { idleStateDef, chaseStateDef, attackStateDef, deathStateDef };

			var distanceCondition = factories.cond.CreateDistanceCondition(Comparison.LessThan, MaxAttackDistance);
			var raycastCondition = factories.cond.CreateRaycastCondition(_raycastMask, MaxAttackDistance);
			var attackCondition = factories.cond.CreateAttackCondition();

			var allTransitions = new List<AITransitionDefinition>
			{
				new("Chase", "Attack", () => distanceCondition.IsMet() && raycastCondition.IsMet() && attackCondition.IsMet()),
				new("Attack", "Chase", () => distanceCondition.IsMet() == false || raycastCondition.IsMet() == false || attackCondition.IsMet() == false)
			};

			var anyTransitions = new List<AITransitionDefinition>
			{
				new(from: null, to: "Death", factories.cond.CreateDeathCondition().IsMet)
			};

			return new AIRecipe(chaseStateDef.State, allStates, allTransitions, anyTransitions);
		}
	}
}
