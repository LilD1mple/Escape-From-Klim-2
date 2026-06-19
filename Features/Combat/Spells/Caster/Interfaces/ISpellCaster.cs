using Cysharp.Threading.Tasks;

namespace EFK2.Features.Combat.Spells.Caster.Interfaces
{
	public interface ISpellCaster
	{
		UniTask CastAsync(float damage);
	}
}
