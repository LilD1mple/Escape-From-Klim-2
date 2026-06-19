using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.AI.Data.Behaviours;
using EFK2.Features.AI.Data.Context;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.AI.Data.Factories
{
	public sealed class SpecialBehaviourFactory
	{
		private readonly AIContext _context;

		[Inject]
		public SpecialBehaviourFactory(AIContext context)
		{
			_context = context;
		}

		public EventBehaviour CreateEventBehaviour(Action action)
		{
			return new EventBehaviour(action);
		}

		public ActionCallBehaviour CreateActionCallBehaviour(string enterCallbackName, string exitCallbackName)
		{
			return new ActionCallBehaviour(_context, enterCallbackName, exitCallbackName);
		}

		public InvincibleBehaviour CreateInvincible()
		{
			return new InvincibleBehaviour(_context);
		}

		public ExplosionDamageBehaviour CreateExplosionBehaviour(IAttackExecutor attackExecutor)
		{
			return new ExplosionDamageBehaviour(attackExecutor);
		}

		public ChangeProjectileBehaviour CreateChangeProjectileBehaviour(IAttackExecutor attackExecutor, AssetReferenceGameObject projectileReference, float damage)
		{
			return new ChangeProjectileBehaviour(attackExecutor, projectileReference, damage);
		}
	}
}
