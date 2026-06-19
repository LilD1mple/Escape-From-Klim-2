using EFK2.Features.Graphics.Quality.Interfaces;
using UnityEngine;

namespace EFK2.Features.Graphics.Quality
{
	public sealed class QualityService : IQualityService
	{
		public void SetQualityLevel(int index)
		{
			if (index >= 0 && index < QualitySettings.names.Length)
			{
				QualitySettings.SetQualityLevel(index, true);
			}
		}

		public void SetVSync(bool vSync)
		{
			QualitySettings.vSyncCount = vSync ? 1 : 0;
		}
	}
}
