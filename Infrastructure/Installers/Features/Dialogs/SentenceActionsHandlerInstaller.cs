using EFK2.Core.Extensions;
using EFK2.Features.Dialogs.Actions;
using EFK2.Features.Dialogs.Actions.Interfaces;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Dialogs
{
	public class SentenceActionsHandlerInstaller : MonoInstaller
	{
		[Header("Source")]
		[SerializeField] private Image _personImage;

		public override void InstallBindings()
		{
			BindSentenceHandler();
		}

		private void BindSentenceHandler()
		{
			Container.BindInterfaceImplementationSingleLazyWithArguments<ISentenceActionsHandler, SentenceActionsHandler>(_personImage);
		}
	}
}