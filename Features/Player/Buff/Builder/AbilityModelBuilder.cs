using Cysharp.Threading.Tasks;
using EFK2.Features.Player.Buff.Builder.Interfaces;
using EFK2.Features.Player.Buff.Data;
using EFK2.Features.Player.Buff.Data.Effects;
using EFK2.Features.Player.Buff.Data.Models;
using EFK2.Features.Player.Buff.Provider.Interfaces;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using Zenject;
using ZLinq;

namespace EFK2.Features.Player.Buff.Builder
{
	public sealed class AbilityModelBuilder : IAbilityModelBuilder
	{
		private readonly Dictionary<AssetReferenceT<AbilityDefinition>, AbilityModel> _cachedModels = new();

		private readonly IAbilityDefinitionLoader _abilityDefinitionLoader;
		private readonly IAbilityDefinitionReleaser _abilityDefinitionReleaser;

		private readonly IAbilityEffectLoader _abilityEffectLoader;
		private readonly IAbilityEffectReleaser _abilityEffectReleaser;

		[Inject]
		public AbilityModelBuilder(IAbilityDefinitionLoader abilityDefinitionLoader, IAbilityDefinitionReleaser abilityDefinitionReleaser, IAbilityEffectLoader abilityEffectLoader, IAbilityEffectReleaser abilityEffectReleaser)
		{
			_abilityDefinitionLoader = abilityDefinitionLoader;
			_abilityDefinitionReleaser = abilityDefinitionReleaser;
			_abilityEffectLoader = abilityEffectLoader;
			_abilityEffectReleaser = abilityEffectReleaser;
		}

		public async UniTask<AbilityModel> BuildModelAsync(AssetReferenceT<AbilityDefinition> definitionReference)
		{
			if (_cachedModels.TryGetValue(definitionReference, out var cachedModel))
				return cachedModel;

			AbilityDefinition abilityAsset = await _abilityDefinitionLoader.LoadAbilityModel(definitionReference);

			if (abilityAsset == null)
				return null;

			var effectLoadTasks = abilityAsset.Effects
				.AsValueEnumerable()
				.Select(reference => _abilityEffectLoader.LoadAbilityEffectAsync(reference))
				.ToList();

			var loadedEffectAssets = await UniTask.WhenAll(effectLoadTasks);

			var effectModels = new List<AbilityEffectModel>();

			for (int i = 0; i < loadedEffectAssets.Length; i++)
			{
				AbilityEffect effectAsset = loadedEffectAssets[i];

				if (effectAsset is ModifyFloatStatEffect modifyStatAsset)
				{
					effectModels.Add(new ModifyFloatStatEffectModel(modifyStatAsset));
				}
			}

			var abilityModel = new AbilityModel(abilityAsset.AbilityID, abilityAsset.Duration, abilityAsset.Color, effectModels);

			_abilityEffectReleaser.ReleaseAllEffects();
			_abilityDefinitionReleaser.ReleaseCurrentDefinition();

			_cachedModels[definitionReference] = abilityModel;

			return abilityModel;
		}
	}
}
