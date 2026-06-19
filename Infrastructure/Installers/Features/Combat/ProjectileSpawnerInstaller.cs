using EFK2.Core.Extensions;
using EFK2.Features.Combat.Projectiles.Factory;
using EFK2.Features.Combat.Projectiles.Factory.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Combat
{
	public class ProjectileSpawnerInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindProjectileSpawner();
		}

		private void BindProjectileSpawner()
		{
			Container.BindInterfaceImplementationSingleLazy<IProjectileSpawner, ObjectPoolProjectileSpawner>();
		}
	}
}
