using EFK2.Core.Extensions;
using EFK2.Features.Player.Buff.Abilities;
using EFK2.Features.Player.Buff.Builder;
using EFK2.Features.Player.Buff.Data;
using EFK2.Features.Player.Buff.Factory;
using EFK2.Features.Player.Buff.Provider;
using EFK2.Features.Player.Buff.Provider.Icon;
using EFK2.Features.Player.Buff.Stats;
using EFK2.Features.Player.Buff.View;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using ZLinq;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class AbilitySystemInstaller : MonoInstaller
	{
		[SerializeField] private StatSystem _statSystem;
		[SerializeField] private AssetReferenceGameObject _buffScaleViewReference;
		[SerializeField] private BuffDisplay _buffDisplay;
		[SerializeField] private List<AbilityDefinitionsMapping> _mappings;
		[SerializeField] private List<IconMapping> _iconMappings;

		public override void InstallBindings()
		{
			BindEffectProvider();

			BindDefinitionProvider();

			BindAbilityBuilder();

			BindAbilityPrewarmer();

			BindStatSystem();

			BindService();

			BindIconProvider();

			BindBuffViewFactory();

			BindIconPrewarmer();

			BindBuffDisplay();
		}

		private void BindBuffDisplay()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyFromInstanceWithArguments(_buffDisplay, _iconMappings);
		}

		private void BindIconPrewarmer()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AbilityIconsPrewarmer>(_iconMappings);
		}

		private void BindBuffViewFactory()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<BuffScaleViewFactory>(_buffScaleViewReference);
		}

		private void BindIconProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableAbilityIconProvider>();
		}

		private void BindEffectProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableAbilityEffectProvider>();
		}

		private void BindDefinitionProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableAbilityProvider>();
		}

		private void BindAbilityBuilder()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AbilityModelBuilder>();
		}

		private void BindAbilityPrewarmer()
		{
			List<AssetReferenceT<AbilityDefinition>> references = _mappings
				.AsValueEnumerable()
				.Select(r => r.AbilityDefinitionReference)
				.ToList();

			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AbilityPrewarmer>(references);
		}

		private void BindStatSystem()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyFromInstance(_statSystem);
		}

		private void BindService()
		{
			var definitionsMap = new Dictionary<string, AssetReferenceT<AbilityDefinition>>();

			for (int i = 0; i < _mappings.Count; i++)
			{
				AbilityDefinitionsMapping group = _mappings[i];

				if (string.IsNullOrEmpty(group.AbilityId) == false && group.AbilityDefinitionReference.CheckAssetReferenceForNotNull())
				{
					definitionsMap.Add(group.AbilityId, group.AbilityDefinitionReference);
				}
			}

			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AbilityService>(definitionsMap);
		}
	}

	[Serializable]
	public sealed class AbilityDefinitionsMapping
	{
		[SerializeField] private string _abilityId;
		[SerializeField] private AssetReferenceT<AbilityDefinition> _abilityDefinitionReference;

		public string AbilityId => _abilityId;
		public AssetReferenceT<AbilityDefinition> AbilityDefinitionReference => _abilityDefinitionReference;
	}

	[Serializable]
	public sealed class IconMapping
	{
		[SerializeField] private string _abilityId;
		[SerializeField] private AssetReferenceSprite _iconReference;

		public string AbilityID => _abilityId;
		public AssetReferenceSprite IconReference => _iconReference;
	}
}
