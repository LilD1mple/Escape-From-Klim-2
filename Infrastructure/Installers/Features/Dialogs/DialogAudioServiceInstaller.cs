using EFK2.Core.Extensions;
using EFK2.Features.Dialogs.Audio;
using EFK2.Features.Dialogs.Audio.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Dialogs
{
	public class DialogAudioServiceInstaller : MonoInstaller
	{
		[Header("Source")]
		[SerializeField] private AudioSource _audioSource;

		public override void InstallBindings()
		{
			BindAudioService();
		}

		private void BindAudioService()
		{
			Container.BindInterfaceImplementationSingleLazyWithArguments<IDialogAudioService, DialogAudioService>(_audioSource);
		}
	}
}