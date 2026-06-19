using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace EFK2.Core.Initialization.Interfaces
{
	public interface ISceneInitializer
	{
		UniTask InitializeSceneAsync(Scene scene);
	}
}
