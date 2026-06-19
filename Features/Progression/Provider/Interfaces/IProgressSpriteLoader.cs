using Cysharp.Threading.Tasks;
using UnityEngine;

namespace EFK2.Features.Progression.Provider.Interfaces
{
	public interface IProgressSpriteLoader
	{
		UniTask<Sprite> LoadSpriteAsync(string spriteKey);
	}
}
