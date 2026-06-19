using Cysharp.Threading.Tasks;
using UnityEngine;

namespace EFK2.Features.Progression.Factory.Interfaces
{
	public interface ISavedProgressRowCreator
	{
		UniTask<SavedProgressRow> CreateAsync(Transform parent, RowArguments arg);
	}
}
