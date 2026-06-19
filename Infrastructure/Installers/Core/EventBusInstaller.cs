using EFK2.Core.Events;
using EFK2.Core.Extensions;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class EventBusInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindEventBus();
		}

		private void BindEventBus()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<EventBus>();
		}
	}
}