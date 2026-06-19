using DG.Tweening;
using EFK2.Features.Player.Shake;
using UnityEngine;

namespace EFK2.Features.UI.HUD.ScreenEffect.Data
{
	[CreateAssetMenu(fileName = "New ScreenSpaceEffect", menuName = "Game/Effects/Screen Space Effect")]
	public class ScreenSpaceEffectDefinition : ScriptableObject
	{
		[Header("Target")]
		[SerializeField] private TargetGraphic _targetGraphic;

		[Header("Fade Animation")]
		[SerializeField] private float _fadeInDuration = 0.25f;
		[SerializeField] private float _holdDuration = 0.1f;
		[SerializeField] private float _fadeOutDuration = 0.5f;
		[SerializeField] private Color _tintColor = Color.white;
		[SerializeField] private Ease _fadeEase = Ease.Linear;

		[Header("Camera Shake")]
		[SerializeField] private bool _enableShake = false;
		[SerializeField] private ShakeIntensity _shakeIntensity = ShakeIntensity.Light;

		public TargetGraphic Target => _targetGraphic;

		public float FadeInDuration => _fadeInDuration;
		public float HoldDuration => _holdDuration;
		public float FadeOutDuration => _fadeOutDuration;

		public Color TintColor => _tintColor;
		public Ease FadeEase => _fadeEase;

		public bool EnableShake => _enableShake;
		public ShakeIntensity ShakeIntensity => _shakeIntensity;
	}
}
