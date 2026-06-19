using EFK2.Features.Player.Healthing;
using UnityEngine;

namespace EFK2.Features.Player.Container.Interfaces
{
	public interface IPlayerContainer
	{
		Health Health { get; }
		Camera PlayerCamera { get; }
		Transform Player { get; }
	}
}
