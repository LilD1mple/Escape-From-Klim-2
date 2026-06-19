using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;
using EFK2.Features.Player.Inventory.Interfaces;
using EFK2.Features.Player.Inventory.ItemMovement.Calculators.Interfaces;
using EFK2.Features.Player.Inventory.ItemMovement.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Inventory.ItemMovement
{
	public class HandAnimationApplier : MonoBehaviour
	{
		private bool _isInitializationCompleted = false;

		private Vector3 _startPosition;
		private Quaternion _startRotation;

		private IInventoryService _inventoryService;
		private IHandAnimationDataProvider _dataProvider;
		private ISceneInitializationAwaiter _sceneInitializationAwaiter;

		private List<IHandAnimationEffect> _effects;

		private const float Smooth = 15f;

		private void Start()
		{
			_startPosition = transform.localPosition;
			_startRotation = transform.localRotation;

			WaitForInitializationComplete().Forget();
		}

		private void LateUpdate()
		{
			if (_dataProvider == null || _effects.Count == 0 || _isInitializationCompleted == false || _inventoryService.IsHasItem == false)
				return;

			ApplyAnimations();
		}

		[Inject]
		public void Construct(IHandAnimationDataProvider dataProvider, ISceneInitializationAwaiter sceneInitializationAwaiter, IInventoryService inventoryService, List<IHandAnimationEffect> effects)
		{
			_dataProvider = dataProvider;
			_effects = effects;
			_inventoryService = inventoryService;
			_sceneInitializationAwaiter = sceneInitializationAwaiter;
		}

		private async UniTask WaitForInitializationComplete()
		{
			await _sceneInitializationAwaiter.Awaitable;

			_isInitializationCompleted = true;
		}

		private void ApplyAnimations()
		{
			Pose finalPose = Pose.identity;

			for (int i = 0; i < _effects.Count; i++)
			{
				IHandAnimationEffect effect = _effects[i];
				finalPose += effect.Calculate(_dataProvider, Time.deltaTime);
			}

			transform.localPosition = Vector3.Lerp(transform.localPosition, _startPosition + finalPose.Position, Time.deltaTime * Smooth);
			transform.localRotation = Quaternion.Slerp(transform.localRotation, _startRotation * finalPose.Rotation, Time.deltaTime * Smooth);
		}
	}
}
