using UnityEngine;

namespace EFK2.Features.Player.Inputs.Keyboard.Interfaces
{
	public interface IKeyboardInputService
	{
		bool GetCurrentPressedKey(out KeyCode pressedKey);
		Vector2 GetMoveInput();
		Vector2 GetSmoothMoveInput();
	}
}