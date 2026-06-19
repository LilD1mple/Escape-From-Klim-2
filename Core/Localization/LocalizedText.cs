using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Localization.Interfaces;
using System.Globalization;
using TMPro;
using UnityEngine;
using Zenject;

namespace EFK2.Core.Localization
{
	[RequireComponent(typeof(TMP_Text))]
	public class LocalizedText : MonoBehaviour, IEventReceiver<LanguageChangedSignal>
	{
		[Header("Source")]
		[SerializeField] private TMP_Text _textField;

		[Header("Key")]
		[SerializeField] private string _localizationKey;

		[Header("TextTransform")]
		[SerializeField] private TextTransform _textTransform = TextTransform.None;

		private EventBus _eventBus;

		private ILocalizationService _localizationService;

		private readonly UniqueId _uniqueId = new();
		public UniqueId Id => _uniqueId;

		[Inject]
		public void Construct(ILocalizationService localizationService, EventBus eventBus)
		{
			_localizationService = localizationService;
			_eventBus = eventBus;
		}

		private void Awake()
		{
			UpdateText();
		}

		private void OnEnable()
		{
			_eventBus.Subscribe(this);
		}

		private void OnDisable()
		{
			_eventBus.Unsubscribe(this);
		}

		public void OnEvent(LanguageChangedSignal @event)
		{
			UpdateText();
		}

		private void UpdateText()
		{
			if (_textField == null || string.IsNullOrEmpty(_localizationKey))
				return;

			string rawValue = _localizationService.GetLocalizedValue(_localizationKey);

			_textField.text = GetProcessedText(rawValue, _textTransform);
		}

		private string GetProcessedText(string rawValue, TextTransform textTransform) => textTransform switch
		{
			TextTransform.None => rawValue,
			TextTransform.Uppercase => rawValue.ToUpper(),
			TextTransform.Lowercase => rawValue.ToLower(),
			TextTransform.TitleCase => CultureInfo.CurrentCulture.TextInfo.ToTitleCase(rawValue.ToLower()),
			_ => rawValue
		};
	}
}
