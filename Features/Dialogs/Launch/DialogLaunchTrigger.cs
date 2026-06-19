using EFK2.Features.Dialogs.Launch.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Dialogs.Launch
{
	public class DialogLaunchTrigger : MonoBehaviour
	{
		[SerializeField] private int _dialogIndex;

		private IDialogLaunchService _dialogLaunchService;

		[Inject]
		public void Construct(IDialogLaunchService dialogLaunchService)
		{
			_dialogLaunchService = dialogLaunchService;
		}

		public void LaunchDialog()
		{
			_dialogLaunchService.LaunchDialog(_dialogIndex);
		}
	}
}
