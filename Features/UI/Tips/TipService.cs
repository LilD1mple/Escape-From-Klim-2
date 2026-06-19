using EFK2.Core.Extensions;
using EFK2.Core.Localization.Interfaces;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.UI.Tips
{
	public sealed class TipService : ITipService
	{
		private readonly ILocalizationService _localizationService;

		private readonly List<string> _localizedKeysTips = new()
		{
			"Tip1",
			"Tip2",
			"Tip3",
			"Tip4",
			"Tip5",
			"Tip6",
			"Tip7",
		};

		private const string TipTextKey = "TipText";

		[Inject]
		public TipService(ILocalizationService localizationService)
		{
			_localizationService = localizationService;
		}

		public string GetNextTip()
		{
			return $"{_localizationService.GetLocalizedValue(TipTextKey)}:\n{_localizationService.GetLocalizedValue(_localizedKeysTips.PickRandomElementInCollection())}";
		}
	}
}
