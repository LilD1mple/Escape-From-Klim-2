using EFK2.Core.Extensions;
using EFK2.Features.Player.Inventory;
using EFK2.Features.Player.Inventory.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class PlayerInventoryServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindInventoryService();
		}

		private void BindInventoryService()
		{
			Container.BindInterfaceImplementationSingleLazy<IInventoryService, PlayerInventory>();
		}
	}
}