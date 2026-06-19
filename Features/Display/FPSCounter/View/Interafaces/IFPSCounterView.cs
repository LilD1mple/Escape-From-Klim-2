using TMPro;

namespace EFK2.Features.Display.FPSCounter.View.Interfaces
{
	public interface IFPSCounterView
	{
		void RegisterText(TMP_Text currentText);
		void SetCounterVisible(bool visible);
		void UnregisterText();
	}
}