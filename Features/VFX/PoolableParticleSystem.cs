using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;

namespace EFK2.Features.VFX
{
	[RequireComponent(typeof(ParticleSystem))]
	public class PoolableParticleSystem : MonoBehaviour, IPoolable
	{
		[SerializeField] private ParticleSystem _particleSystem;

		public void OnSpawn()
		{
			_particleSystem.Play(true);
		}

		public void OnDespawn()
		{
			_particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
		}
	}
}
