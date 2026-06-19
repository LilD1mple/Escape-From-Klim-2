using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EFK2.EditorTools
{
	public class SceneIDMapTerminator : Editor
	{
		[MenuItem("Tools/Nuke SceneIDMap")]
		public static void NukeSceneIDMap()
		{
			int destroyedCount = 0;

			// Resources.FindObjectsOfTypeAll находит ВООБЩЕ ВСЕ объекты, даже скрытые
			GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();

			foreach (GameObject go in allObjects)
			{
				if (go.name == "SceneIDMap")
				{
					// Снимаем броню
					go.hideFlags = HideFlags.None;

					// Уничтожаем
					DestroyImmediate(go);
					destroyedCount++;
				}
			}

			if (destroyedCount > 0)
			{
				Debug.Log($"<color=red>Уничтожено {destroyedCount} объектов SceneIDMap!</color>");
				EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
			}
			else
			{
				Debug.Log("Объекты SceneIDMap не найдены.");
			}
		}
	}
}