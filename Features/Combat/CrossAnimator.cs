using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace EFK2.Features.Combat
{
	public class CrossAnimator : MonoBehaviour
	{
		[Header("Source")]
		[SerializeField] private Transform _crossTransform;

		[Header("Settings")]
		[SerializeField] private float _attackHeight = 1f;
		[SerializeField] private float _animationDuration = 0.5f;
		[SerializeField] private Ease _attackEase;

		[Header("Rotation")]
		[SerializeField] private Vector3 _targetRotation;
		[SerializeField] private Vector3 _previousRotation;

		public async UniTask PlayAttackAnimationAsync(float speedMultiplier = 1.0f)
		{
			float actualDuration = _animationDuration / speedMultiplier;

			UniTask crossDownwardMotionAnimation = _crossTransform.DOLocalMoveY(Vector3.zero.y - _attackHeight, actualDuration / 2).SetEase(_attackEase).ToUniTask();
			UniTask crossDownwardRotationAnimation = _crossTransform.DOLocalRotate(_targetRotation, actualDuration / 2).SetEase(_attackEase).ToUniTask();

			await UniTask.WhenAll(crossDownwardMotionAnimation, crossDownwardRotationAnimation);

			UniTask crossUpwardMotionAnimation = _crossTransform.DOLocalMoveY(Vector3.zero.y, actualDuration / 2).SetEase(_attackEase).ToUniTask();
			UniTask crossUpwardRotationAnimation = _crossTransform.DOLocalRotate(_previousRotation, actualDuration / 2).SetEase(_attackEase).ToUniTask();

			await UniTask.WhenAll(crossUpwardMotionAnimation, crossUpwardRotationAnimation);
		}
	}
}
