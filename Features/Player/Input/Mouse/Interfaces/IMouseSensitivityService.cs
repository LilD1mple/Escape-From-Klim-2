namespace EFK2.Features.Player.Inputs.Mouse.Interfaces
{
	public interface IMouseSensitivityService
	{
		float MouseSensitivity { get; }
		void SetMouseSensitivity(float mouseSensitivity);
		void ResetSensitivity(float defaultSensitivity);
	}
}
