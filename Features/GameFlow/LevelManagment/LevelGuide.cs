using EFK2.Core.Localization.Interfaces;
using EFK2.Features.GameFlow.Start;
using EFK2.Features.GameFlow.Start.Interfaces;
using EFK2.Features.UI.HUD.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.GameFlow.LevelManagment
{
	public class LevelGuide : MonoBehaviour, IStartable
	{
		private StartableService _startableService;

		private IPlayerMessangerService _playerMessanger;
		private ILocalizationService _localizationService;

		private const string MessageKey = "StartGuideMessage";

		[Inject]
		public void Construct(StartableService startableService, IPlayerMessangerService textAnimator, ILocalizationService localizationService)
		{
			_startableService = startableService;
			_playerMessanger = textAnimator;
			_localizationService = localizationService;
		}

		private void OnEnable()
		{
			_startableService.Register(this);
		}

		private void OnDisable()
		{
			_startableService.Unregister(this);
		}

		public void StartGame()
		{
			_playerMessanger.ShowMessage(_localizationService.GetLocalizedValue(MessageKey));
		}
	}
}