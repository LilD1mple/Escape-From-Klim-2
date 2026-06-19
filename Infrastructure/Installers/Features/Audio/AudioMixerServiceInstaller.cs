using EFK2.Core.Extensions;
using EFK2.Features.Audio;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Audio
{
	public class AudioMixerServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindAudioService();
		}

		private void BindAudioService()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AudioMixerService>();
		}
	}
}