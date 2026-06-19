using EFK2.Features.Player.Target.Interfaces;
using UnityEngine;

namespace EFK2.Features.Player.Target
{
	public sealed class TargetingService : ITargetProvider
	{
		private readonly float _maxRaycastMagnitude;

		private readonly LayerMask _searchLayer;
		private readonly Transform _origin;

		public TargetingService(Transform origin, LayerMask searchLayer, float maxRaycastMagnitude)
		{
			_origin = origin;
			_searchLayer = searchLayer;
			_maxRaycastMagnitude = maxRaycastMagnitude;
		}

		public bool TryGetTargetPosition(out Vector3 position)
		{
			position = Vector3.zero;

			if (_origin == null)
			{
				Debug.LogError($"[{nameof(TargetingService)}] Origin (игрок) не зарегистрирован!");
				return false;
			}

			if (Physics.Raycast(_origin.position, Vector3.down, out var hitInfo, _maxRaycastMagnitude, _searchLayer))
			{
				position = hitInfo.point;
				return true;
			}

			position = _origin.position;
			return false;
		}
	}
}