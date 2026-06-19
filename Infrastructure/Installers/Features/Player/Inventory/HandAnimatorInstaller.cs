using EFK2.Core.Extensions;
using EFK2.Features.Player;
using EFK2.Features.Player.Inventory.ItemMovement.Calculators;
using EFK2.Features.Player.Inventory.ItemMovement.Calculators.Interfaces;
using EFK2.Features.Player.Inventory.ItemMovement.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class HandAnimatorInstaller : MonoInstaller
	{
		[Header("Main")]
		[SerializeField] private PlayerFacade _playerFacade;

		[Header("HeadBob")]
		[SerializeField] private float _amount = 0.005f;
		[SerializeField] private float _sprintAmount = 1.4f;
		[SerializeField] private float _frequency = 13f;
		[SerializeField] private float _smooth = 24.2f;
		[SerializeField] private float _toggleSpeed = 1.5f;
		[SerializeField] private float _rotationMultipler = 6f;

		[Header("Sway")]
		[SerializeField] private float _swaySmooth = 4f;
		[SerializeField] private float _swayAmount = 0.03f;
		[SerializeField] private float _maxAmount = 0.04f;
		[SerializeField] private float _rotationSmooth = 4.0f;
		[SerializeField] private float _rotationAmount = 1.0f;
		[SerializeField] private float _maxRotationAmount = 5.0f;
		[SerializeField] private float _rotationMovementMultipler = 1.0f;

		public override void InstallBindings()
		{
			BindHandDataProvider();

			BindHeadbobCalculator();

			BindSwayCalculator();
		}

		private void BindSwayCalculator()
		{
			Container.BindInterfaceImplementationSingleLazyWithArguments<IHandAnimationEffect, SwayCalculator>(_swaySmooth, _swayAmount, _maxAmount, _rotationSmooth, _rotationAmount, _maxRotationAmount, _rotationMovementMultipler);
		}

		private void BindHeadbobCalculator()
		{
			Container.BindInterfaceImplementationSingleLazyWithArguments<IHandAnimationEffect, HeadBobCalculator>(_amount, _sprintAmount, _frequency, _smooth, _toggleSpeed, _rotationMultipler);
		}

		private void BindHandDataProvider()
		{
			Container.BindInterfaceImplementationSingleLazyFromInstance<IHandAnimationDataProvider, PlayerFacade>(_playerFacade);
		}
	}
}
