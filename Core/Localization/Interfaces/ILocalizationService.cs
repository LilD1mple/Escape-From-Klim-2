namespace EFK2.Core.Localization.Interfaces
{
	public interface ILocalizationService
	{
		Language CurrentLanguage { get; }
		void SetLanguage(int languageIndex);
		string GetLocalizedValue(string key);
	}
}
