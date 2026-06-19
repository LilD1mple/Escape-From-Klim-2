namespace EFK2.Features.Display.ScreenService.Interfaces
{
	public interface IScreenService
	{
		int ResolutionIndex { get; }
		bool FullScreen { get; }

		void SetScreenState(bool state);
		void SetScreenResolution(int index);
	}
}
