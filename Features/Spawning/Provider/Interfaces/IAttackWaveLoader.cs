using Cysharp.Threading.Tasks;
using EFK2.Features.GameFlow.LevelManagment;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Spawning.Provider.Interfaces
{
	public interface IAttackWaveLoader
	{
		UniTask<AttackWave> LoadWaveAsync(AssetReferenceT<AttackWave> waveReference);
	}
}
