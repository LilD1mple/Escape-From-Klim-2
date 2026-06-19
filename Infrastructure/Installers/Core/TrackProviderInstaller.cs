using EFK2.Core.Extensions;
using EFK2.Features.Audio.Providers;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class TrackProviderInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindTrackProvider();
		}

		private void BindTrackProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableTrackProvider>();
		}
	}
}
