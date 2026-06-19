using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFK2.EditorTools.Finder
{
	public class MissingScriptFinder : EditorWindow
	{
		private string _guidToSearch = "";
		private string _searchResult = "";

		[MenuItem("Tools/Missing Script Helper")]
		public static void ShowWindow()
		{
			GetWindow<MissingScriptFinder>("Missing Script Helper");
		}

		void OnGUI()
		{
			EditorGUILayout.LabelField("Step 1: Find Objects with Missing Scripts", EditorStyles.boldLabel);
			if (GUILayout.Button("Find and Identify in Active Scene"))
			{
				FindObjectsWithMissingScripts();
			}
			EditorGUILayout.LabelField("Step 2: Find Script by GUID", EditorStyles.boldLabel);
			_guidToSearch = EditorGUILayout.TextField("Paste GUID Here:", _guidToSearch);
			if (GUILayout.Button("Find Asset from GUID"))
			{
				FindAssetByGuid();
			}
			if (!string.IsNullOrEmpty(_searchResult))
			{
				EditorGUILayout.HelpBox(_searchResult, MessageType.Info);
			}
		}

		private static void FindObjectsWithMissingScripts()
		{
			var scene = SceneManager.GetActiveScene();
			if (string.IsNullOrEmpty(scene.path))
			{
				Debug.LogError("Scene must be saved to disk to read its contents. Please save the scene and try again.");
				return;
			}

			string sceneContent = File.ReadAllText(scene.path);

			var rootObjects = scene.GetRootGameObjects();
			int count = 0;

			Debug.Log($"<color=cyan><b>--- Starting search for missing scripts in scene '{scene.name}' ---</b></color>");

			foreach (var go in rootObjects)
			{
				FindInGameObject(go, sceneContent, ref count);
			}

			if (count == 0)
			{
				Debug.Log("<color=green><b>Hooray! No GameObjects with missing scripts found in this scene.</b></color>");
			}
			else
			{
				Debug.LogWarning($"<b>Found {count} GameObject(s) with missing scripts. See details above.</b>");
			}
		}

		private static void FindInGameObject(GameObject go, string sceneContent, ref int count)
		{
			Component[] components = go.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				if (components[i] == null)
				{
					count++;

					string scriptName = FindScriptNameInSceneFile(go, i, sceneContent);

					if (!string.IsNullOrEmpty(scriptName))
					{
						Debug.LogError($"Missing script on: <b>{GetFullPath(go)}</b>. The script was likely named: <b>{scriptName}</b>", go);
					}
					else
					{
						Debug.LogError($"Missing script on: <b>{GetFullPath(go)}</b>. Could not automatically determine script name. Please find its GUID manually in the scene file.", go);
					}
					EditorGUIUtility.PingObject(go);
				}
			}

			foreach (Transform child in go.transform)
			{
				FindInGameObject(child.gameObject, sceneContent, ref count);
			}
		}

		private static string FindScriptNameInSceneFile(GameObject go, int componentIndex, string sceneContent)
		{
			var so = new SerializedObject(go);
			var goFileIdProp = so.FindProperty("m_LocalIdentfierInFile");
			if (goFileIdProp == null) return null;

			string goFileId = goFileIdProp.longValue.ToString();

			string pattern = @"--- !u!114 &(\d+)\s*MonoBehaviour:[\s\S]*?m_GameObject: {fileID: " + goFileId + @"}[\s\S]*?m_Script: {fileID: 0";
			MatchCollection matches = Regex.Matches(sceneContent, pattern);

			if (matches.Count > componentIndex)
			{
				string monoBehaviourBlock = matches[componentIndex].Value;

				string classPattern = @"m_EditorClassIdentifier: ([\w\.]+)";
				Match classMatch = Regex.Match(monoBehaviourBlock, classPattern);

				if (classMatch.Success)
				{
					return classMatch.Groups[1].Value;
				}
			}

			return null;
		}

		private void FindAssetByGuid()
		{
			if (string.IsNullOrWhiteSpace(_guidToSearch))
			{
				_searchResult = "Please enter a GUID to search for.";
				return;
			}

			string trimmedGuid = _guidToSearch.Trim();
			string path = AssetDatabase.GUIDToAssetPath(trimmedGuid);

			if (!string.IsNullOrEmpty(path))
			{
				_searchResult = $"Asset Found!\nPath: {path}\nName: {Path.GetFileName(path)}";
				Object foundAsset = AssetDatabase.LoadAssetAtPath<Object>(path);
				if (foundAsset != null)
				{
					EditorGUIUtility.PingObject(foundAsset);
				}
			}
			else
			{
				_searchResult = $"No asset found for GUID: {trimmedGuid}\n\nThe corresponding .meta file might have been deleted, or the GUID is incorrect.";
			}
		}

		private static string GetFullPath(GameObject go)
		{
			return go.transform.parent == null ? go.name : GetFullPath(go.transform.parent.gameObject) + "/" + go.name;
		}
	}
}