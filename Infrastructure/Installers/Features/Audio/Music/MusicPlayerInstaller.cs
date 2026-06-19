using EFK2.Core.Extensions;
using EFK2.Features.Audio.Music;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Audio
{
	public class MusicPlayerInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindPlayer();
		}

		private void BindPlayer()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<MusicPlayer>();
		}
	}
}
