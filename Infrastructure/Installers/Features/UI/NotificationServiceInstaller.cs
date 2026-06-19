using EFK2.Core.Extensions;
using EFK2.Features.UI.Notifications;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.UI
{
	public class NotificationServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindNotifications();
		}

		private void BindNotifications()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<NotificationService>();
		}
	}
}
