using EFK2.Core.Initialization.Interfaces;
using EFK2.Features.Player.Buff.Factory;
using UnityEngine;
using UnityEngine.UI;

namespace EFK2.Features.Player.Buff.View
{
	public class BuffScaleView : MonoBehaviour, IInitializable<BuffViewArguments>
	{
		[SerializeField] private Image _icon;
		[SerializeField] private Image _timerFill;

		private float _totalDuration;
		private float _timeRemaining;

		private void Update()
		{
			if (_timeRemaining > 0)
			{
				_timeRemaining -= Time.deltaTime;
				UpdateFill();
			}
		}

		public void Initialize(BuffViewArguments args)
		{
			_icon.sprite = args.IconSprite;
			_timerFill.color = args.Color;
			_totalDuration = args.Duration;
			_timeRemaining = args.Duration;

			UpdateFill();
		}

		private void UpdateFill()
		{
			_timerFill.fillAmount = _timeRemaining / _totalDuration;
		}
	}
}
