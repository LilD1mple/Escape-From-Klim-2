using DG.Tweening;
using EFK2.Features.Dialogs.Actions.Handlers.Interfaces;
using UnityEngine.UI;

namespace EFK2.Features.Dialogs.Actions.Handlers
{
	public sealed class DisappearanceActionHandler : IActionHandler
	{
		private readonly Image _personImage;

		private readonly float _duration;

		private const float EndValue = 0f;

		public DisappearanceActionHandler(Image personImage, float duration)
		{
			_personImage = personImage;
			_duration = duration;
		}

		public void Handle()
		{
			_personImage.DOFade(EndValue, _duration);
		}
	}
}
