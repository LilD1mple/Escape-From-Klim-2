namespace EFK2.Features.Display.FPSCounter.Interfaces
{
	public interface IFPSCounterService
	{
		int GetFPSCount();
		void SetFPSLimit(int count);
	}
}
