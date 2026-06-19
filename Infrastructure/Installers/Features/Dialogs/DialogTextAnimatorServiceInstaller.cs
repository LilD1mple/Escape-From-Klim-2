using EFK2.Core.Extensions;
using EFK2.Features.Dialogs.Text;
using EFK2.Features.Dialogs.Text.Interfaces;
using TMPro;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Dialogs
{
	public class DialogTextAnimatorServiceInstaller : MonoInstaller
	{
		[Header("Source")]
		[SerializeField] private TMP_Text _personNameText;
		[SerializeField] private TMP_Text _personPhraseText;

		[Header("Constants")]
		[SerializeField] private float _writeDelay;

		public override void InstallBindings()
		{
			BindTextAnimator();
		}

		private void BindTextAnimator()
		{
			Container.BindInterfaceImplementationSingleLazyWithArguments<ITextAnimatorService, DialogTextAnimatorService>(_personNameText, _personPhraseText, _writeDelay);
		}
	}
}