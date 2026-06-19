namespace EFK2.Features.Dialogs.Launch.Interfaces
{
	public interface IDialogLaunchService
	{
		int GetCurrentDialog();
		void LaunchDialog(int dialogIndex);
	}
}
