namespace EFK2.Features.Player.Inputs.Mouse.Interfaces
{
	public interface IMouseInputService
	{
		IMouseSensitivityService MouseSensitivityService { get; }
		float GetMouseLookX();
		float GetMouseLookY();
		float GetSmoothMouseLookX();
		float GetSmoothMouseLookY();
		void SetCursorState(bool state);
	}
}