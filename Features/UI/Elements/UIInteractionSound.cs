using EFK2.Features.Audio.Player.SFX.Interfaces;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace EFK2.Features.UI.Elements
{
	public class UIInteractionSound : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler
	{
		[Header("Enables")]
		[SerializeField] private bool _enableHoverSound = true;
		[SerializeField] private bool _enableClickSound = true;

		[Header("Sounds")]
		[SerializeField] private AudioClip _hoverSoundClip;
		[SerializeField] private AudioClip _clickSoundClip;

		private ISFXPlayer _sFXPlayer;

		[Inject]
		public void Construct(ISFXPlayer sFXPlayer)
		{
			_sFXPlayer = sFXPlayer;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (_enableClickSound == false)
				return;

			_sFXPlayer.Play2D(_clickSoundClip);
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (_enableHoverSound == false)
				return;

			_sFXPlayer.Play2D(_hoverSoundClip);
		}
	}
}
