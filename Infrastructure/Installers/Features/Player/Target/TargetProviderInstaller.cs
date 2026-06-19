using EFK2.Core.Extensions;
using EFK2.Features.Player.Target;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class TargetProviderInstaller : MonoInstaller
	{
		[SerializeField] private float _maxRaycastMagnitude;
		[SerializeField] private Transform _origin;
		[SerializeField] private LayerMask _layerMask;

		public override void InstallBindings()
		{
			BindProvider();
		}

		private void BindProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<TargetingService>(_origin, _layerMask, _maxRaycastMagnitude);
		}
	}
}