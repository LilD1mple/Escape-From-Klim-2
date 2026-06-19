using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFK2.EditorTools.Finder
{
	public class MissingScriptCleaner : Editor
	{
		[MenuItem("Tools/Clean Hidden Missing Scripts")]
		public static void CleanMissingScripts()
		{
			int totalRemovedCount = 0;

			// Получаем все корневые объекты на текущей сцене, включая скрытые
			GameObject[] rootObjects = SceneManager.GetActiveScene().GetRootGameObjects();

			foreach (GameObject root in rootObjects)
			{
				// Рекурсивно удаляем missing scripts с корня и всех его детей
				totalRemovedCount += CleanObject(root);
			}

			if (totalRemovedCount > 0)
			{
				Debug.Log($"<color=green>Успешно удалено {totalRemovedCount} 'Missing Scripts', включая скрытые объекты!</color>");
				// Помечаем сцену как измененную, чтобы ее можно было сохранить
				UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
			}
			else
			{
				Debug.Log("Потерянных скриптов не найдено.");
			}
		}

		private static int CleanObject(GameObject go)
		{
			int removedCount = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);

			foreach (Transform child in go.transform)
			{
				removedCount += CleanObject(child.gameObject);
			}

			return removedCount;
		}
	}
}