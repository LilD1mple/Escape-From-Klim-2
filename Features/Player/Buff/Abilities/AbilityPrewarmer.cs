using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Player.Buff.Builder.Interfaces;
using EFK2.Features.Player.Buff.Data;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using Zenject;
using ZLinq;

namespace EFK2.Features.Player.Buff.Abilities
{
	public sealed class AbilityPrewarmer : IAsyncInitializable
	{
		private readonly List<AssetReferenceT<AbilityDefinition>> _definitionReferences;

		private readonly IAbilityModelBuilder _abilityModelBuilder;

		[Inject]
		public AbilityPrewarmer(IAbilityModelBuilder abilityModelBuilder, List<AssetReferenceT<AbilityDefinition>> definitionReferences)
		{
			_abilityModelBuilder = abilityModelBuilder;
			_definitionReferences = definitionReferences;
		}

		public async UniTask InitializeAsync()
		{
			await PreloadAbilityDefinitions();
		}

		private async UniTask PreloadAbilityDefinitions()
		{
			var prewarmTasks = _definitionReferences
				.AsValueEnumerable()
				.Select(id => _abilityModelBuilder.BuildModelAsync(id))
				.ToList();

			await UniTask.WhenAll(prewarmTasks);
		}
	}
}
