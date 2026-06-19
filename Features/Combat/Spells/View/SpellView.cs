using DG.Tweening;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.Combat.Spells.View
{
	public class SpellView : MonoBehaviour, IEventReceiver<InputKeyChangedSignal>
	{
		[Header("Source")]
		[SerializeField] private SpellPresenter _spellPresenter;

		[Header("Icon Variants")]
		[SerializeField] private Sprite _chargedSpellIcon;
		[SerializeField] private Sprite _unchargedSpellIcon;

		[Header("Components")]
		[SerializeField] private Image _magicIcon;
		[SerializeField] private Image _spellChargeFill;
		[SerializeField] private TMP_Text _magicSpellKeyText;

		[Header("Constants")]
		[SerializeField] private float _fillAlphaChannel;
		[SerializeField] private string _spellKeyName;

		private EventBus _eventBus;

		private IKeyboardUpdateService _keyboardUpdateService;

		private readonly UniqueId _uniqueId = new();

		public UniqueId Id => _uniqueId;

		private void Start()
		{
			UpdateKey(_keyboardUpdateService.KeyValues[_spellKeyName]);
		}

		[Inject]
		public void Construct(IKeyboardUpdateService keyboardUpdateService, EventBus eventBus)
		{
			_keyboardUpdateService = keyboardUpdateService;
			_eventBus = eventBus;
		}

		public void Activate()
		{
			_eventBus.Subscribe(this);

			_spellPresenter.ChargePercentageChange += OnRemainingTimeChanged;
			_spellPresenter.CasCastChange += OnSpellChargeChanged;
		}

		public void Deactivate()
		{
			_eventBus.Unsubscribe(this);

			_spellPresenter.ChargePercentageChange -= OnRemainingTimeChanged;
			_spellPresenter.CasCastChange -= OnSpellChargeChanged;
		}

		public void OnEvent(InputKeyChangedSignal @event)
		{
			if (@event.Key == _spellKeyName)
				UpdateKey(@event.KeyCode);
		}

		private void OnRemainingTimeChanged(float value)
		{
			_spellChargeFill.fillAmount = value;
		}

		private void OnSpellChargeChanged(bool charge)
		{
			_magicIcon.sprite = charge ? _chargedSpellIcon : _unchargedSpellIcon;

			_spellChargeFill.DOFade(charge ? 0f : _fillAlphaChannel, 0f);

			_magicSpellKeyText.enabled = charge;
		}

		private void UpdateKey(KeyCode keyCode)
		{
			_magicSpellKeyText.text = keyCode.ToString();
		}
	}
}