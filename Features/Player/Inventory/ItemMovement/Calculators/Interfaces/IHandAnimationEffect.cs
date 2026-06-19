using EFK2.Features.Player.Inventory.ItemMovement.Interfaces;

namespace EFK2.Features.Player.Inventory.ItemMovement.Calculators.Interfaces
{
	public interface IHandAnimationEffect
	{
		Pose Calculate(IHandAnimationDataProvider data, float deltaTime);
	}
}
