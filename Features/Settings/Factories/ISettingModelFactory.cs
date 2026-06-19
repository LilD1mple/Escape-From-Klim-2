using EFK2.Features.Settings.Interfaces;
using System.Collections.Generic;

namespace EFK2.Features.Settings.Factories
{
	public interface ISettingModelFactory
	{
		IEnumerable<ISettingModel> CreateModels();
	}
}
