namespace EFK2.Features.Progression.Interfaces
{
	public interface IProgressDataFactory
	{
		ProgressData Create(int dialogIndex, string progress, string progressSpriteName);
	}
}
