namespace EFK2.Features.Player.Buff.Stats.Interfaces
{
	public interface IStatSystem
	{
		IStat<T> GetStat<T>(string id);
	}
}
