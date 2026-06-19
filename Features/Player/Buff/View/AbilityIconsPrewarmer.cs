using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Player.Buff.Provider.Icon.Interfaces;
using EFK2.Infrastructure.Installers.Features.Player;
using System.Collections.Generic;
using Zenject;
using ZLinq;

namespace EFK2.Features.Player.Buff.View
{
	public sealed class AbilityIconsPrewarmer : IAsyncInitializable
	{
		private readonly List<IconMapping> _iconMappings;
		private readonly IAbilityIconLoader _iconLoader;

		[Inject]
		public AbilityIconsPrewarmer(IAbilityIconLoader abilityIconLoader, List<IconMapping> iconMappings)
		{
			_iconLoader = abilityIconLoader;
			_iconMappings = iconMappings;
		}

		public async UniTask InitializeAsync()
		{
			await PreloadBuffIconsAsync();
		}

		private async UniTask PreloadBuffIconsAsync()
		{
			var prewarmTasks = _iconMappings
				.AsValueEnumerable()
				.Select(map => _iconLoader.LoadAbilityIconAsync(map.IconReference))
				.ToList();

			await UniTask.WhenAll(prewarmTasks);
		}
	}
}
