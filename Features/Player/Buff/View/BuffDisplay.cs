using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Features.Player.Buff.Abilities.Interfaces;
using EFK2.Features.Player.Buff.Data.Models;
using EFK2.Features.Player.Buff.Factory;
using EFK2.Features.Player.Buff.Factory.Interfaces;
using EFK2.Features.Player.Buff.Provider.Icon.Interfaces;
using EFK2.Infrastructure.Installers.Features.Player;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using ZLinq;

namespace EFK2.Features.Player.Buff.View
{
	public class BuffDisplay : MonoBehaviour, IInitializable<List<IconMapping>>
	{
		[Header("Configuration")]
		[SerializeField] private Transform _iconsParent;

		private List<IconMapping> _iconMappings;

		private IAbilityService _abilityService;
		private IAbilityIconLoader _iconLoader;

		private IBuffScaleCreator _buffCreator;
		private IBuffScaleReleaser _buffReleaser;

		private readonly Dictionary<string, BuffScaleView> _activeBuffViews = new();

		[Inject]
		public void Construct(IAbilityService abilityService, IAbilityIconLoader abilityIconLoader, IBuffScaleCreator buffScaleCreator, IBuffScaleReleaser buffScaleReleaser)
		{
			_abilityService = abilityService;
			_iconLoader = abilityIconLoader;
			_buffCreator = buffScaleCreator;
			_buffReleaser = buffScaleReleaser;
		}

		private void OnEnable()
		{
			_abilityService.OnAbilityActivated += OnAbilityActivated;
			_abilityService.OnAbilityDeactivated += OnAbilityDeactivated;
		}

		private void OnDisable()
		{
			_abilityService.OnAbilityActivated -= OnAbilityActivated;
			_abilityService.OnAbilityDeactivated -= OnAbilityDeactivated;
		}

		public void Initialize(List<IconMapping> args)
		{
			_iconMappings = args;
		}

		private void OnAbilityActivated(AbilityStateArgs args)
		{
			InitializeViewAsync(args).Forget();
		}

		private void OnAbilityDeactivated(AbilityStateArgs args)
		{
			if (_activeBuffViews.TryGetValue(args.AbilityID, out var buffView))
			{
				_buffReleaser.Release(buffView);
				_activeBuffViews.Remove(args.AbilityID);
			}
		}

		private async UniTask InitializeViewAsync(AbilityStateArgs args)
		{
			var iconReference = _iconMappings.AsValueEnumerable().FirstOrDefault(a => a.AbilityID == args.AbilityID)?.IconReference;
			var iconSprite = await _iconLoader.LoadAbilityIconAsync(iconReference);

			var buffView = await _buffCreator.CreateViewAsync(_iconsParent, new BuffViewArguments(iconSprite, args.Model.Color, args.Duration));

			if (buffView != null)
			{
				_activeBuffViews[args.AbilityID] = buffView;
			}
		}
	}
}
