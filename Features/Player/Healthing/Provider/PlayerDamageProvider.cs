using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Healthing.Provider.Interfaces;
using Zenject;

namespace EFK2.Features.Player.Healthing.Provider
{
	public sealed class PlayerDamageProvider : IPlayerDamageProvider
	{
		private readonly Health _health;

		[Inject]
		public PlayerDamageProvider(IPlayerContainer playerContainer)
		{
			_health = playerContainer.Health;
		}

		public void TakeDamage(float damage)
		{
			_health.TakeDamage(damage);
		}
	}
}
