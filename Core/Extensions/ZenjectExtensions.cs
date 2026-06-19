using EFK2.Core.Initialization.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Core.Extensions
{
	public static class ZenjectExtensions
	{
		public static void BindInterfacesAndSelfToSingleLazy<T>(this DiContainer container) where T : class
		{
			container
				.BindInterfacesAndSelfTo<T>()
				.FromNew()
				.AsSingle();
		}

		public static void BindInterfacesAndSelfToSingleNonLazy<T>(this DiContainer container) where T : class
		{
			container
				.BindInterfacesAndSelfTo<T>()
				.FromNew()
				.AsSingle()
				.NonLazy();
		}

		public static void BindInterfacesAndSelfToSingleLazyWithArguments<T>(this DiContainer container, params object[] args) where T : class
		{
			container
				.BindInterfacesAndSelfTo<T>()
				.FromNew()
				.AsSingle()
				.WithArguments(args);
		}

		public static void BindInterfacesAndSelfToSingleNonLazyWithArguments<T>(this DiContainer container, params object[] args) where T : class
		{
			container
				.BindInterfacesAndSelfTo<T>()
				.FromNew()
				.AsSingle()
				.WithArguments(args)
				.NonLazy();
		}

		public static void BindInterfacesAndSelfToSingleNonLazyFromInstance<T>(this DiContainer container, T instance)
		{
			container
				.BindInterfacesAndSelfTo<T>()
				.FromInstance(instance)
				.AsSingle()
				.NonLazy();
		}

		public static void BindInterfacesAndSelfToSingleNonLazyFromInstanceWithArguments<T, TArgs>(this DiContainer container, T instance, TArgs args) where T : Component, IInitializable<TArgs>
		{
			container
				.BindInterfacesAndSelfTo<T>()
				.FromInstance(instance)
				.AsSingle()
				.NonLazy();

			instance.Initialize(args);
		}

		public static void BindInterfaceImplementationSingleLazy<TInterface, TImplementation>(this DiContainer container) where TImplementation : class, TInterface
		{
			container
				.Bind<TInterface>()
				.To<TImplementation>()
				.FromNew()
				.AsSingle();
		}

		public static void BindInterfaceImplementationTransientLazy<TInterface, TImplementation>(this DiContainer container) where TImplementation : class, TInterface
		{
			container
				.Bind<TInterface>()
				.To<TImplementation>()
				.FromNew()
				.AsTransient();
		}

		public static void BindImplementationSingleLazy<TImplementation>(this DiContainer container) where TImplementation : class
		{
			container
				.Bind<TImplementation>()
				.FromNew()
				.AsSingle();
		}

		public static void BindInterfaceImplementationSingleLazyFromInstance<TInterface, TImplementation>(this DiContainer container, TImplementation instance) where TImplementation : Component, TInterface
		{
			container
				.Bind<TInterface>()
				.To<TImplementation>()
				.FromInstance(instance)
				.AsSingle();
		}

		public static void BindInterfaceImplementationSingleLazyWithArguments<TInterface, TImplementation>(this DiContainer container, params object[] args) where TImplementation : class, TInterface
		{
			container
				.Bind<TInterface>()
				.To<TImplementation>()
				.FromNew()
				.AsSingle()
				.WithArguments(args);
		}

		public static void BindInterfaceImplementationSingleNonLazy<TInterface, TImplementation>(this DiContainer container) where TImplementation : class, TInterface
		{
			container
				.Bind<TInterface>()
				.To<TImplementation>()
				.FromNew()
				.AsSingle()
				.NonLazy();
		}
	}
}
