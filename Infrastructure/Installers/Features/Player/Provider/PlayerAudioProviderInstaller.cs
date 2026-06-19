using EFK2.Core.Extensions;
using EFK2.Features.Player.Provider.Audio;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class PlayerAudioProviderInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindAudioProvider();
		}

		private void BindAudioProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AddressablePlayerAudioProvider>();
		}
	}
}
