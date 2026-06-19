using EFK2.Core.Extensions;
using EFK2.Features.Audio;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Audio
{
	public class BackgroundMusicServiceInstaller : MonoInstaller
	{
		[SerializeField] private AudioSource _audioSource;
		[SerializeField] private AudioGroup _mixerGroup;

		public override void InstallBindings()
		{
			BindMusicService();
		}

		private void BindMusicService()
		{
			Container.BindInterfacesAndSelfToSingleLazyWithArguments<BackgroundMusicService>(_audioSource, _mixerGroup);
		}
	}
}