namespace EFK2.Features.Player.Buff.Data.Models
{
	public readonly struct AbilityStateArgs
	{
		public AbilityStateArgs(string abilityId, float duration, AbilityModel model)
		{
			AbilityID = abilityId;
			Duration = duration;
			Model = model;
		}

		public string AbilityID { get; }
		public float Duration { get; }
		public AbilityModel Model { get; }
	}
}
