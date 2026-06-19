using Cysharp.Threading.Tasks;
using EFK2.Features.Player.Buff.View;
using UnityEngine;

namespace EFK2.Features.Player.Buff.Factory.Interfaces
{
	public interface IBuffScaleCreator
	{
		UniTask<BuffScaleView> CreateViewAsync(Transform parent, BuffViewArguments args);
	}
}
