namespace EFK2.Features.Settings.Interfaces
{
	public interface ISettingPresenter
	{
		string SettingKey { get; }
		bool IsBound { get; }
	}

	public interface ISettingPresenter<T> : ISettingPresenter
	{
		void Bind(ISettingModel<T> model);
		void Unbind();
	}
}
