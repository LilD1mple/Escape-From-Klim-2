namespace EFK2.Features.Audio.Interfaces
{
	public interface IAudioSettingsService
	{
		void SetNormalizedVolume(AudioGroup group, float normalizedValue);
		float GetNormalizedVolume(AudioGroup group);
	}
}
