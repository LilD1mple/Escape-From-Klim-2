using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

#if UNITY_ADDRESSABLES
using UnityEditor.AddressableAssets;
#endif

namespace EFK2.EditorTools.Finder
{
	public class FindUnusedAssetsWindow : EditorWindow
	{
		private List<string> _unusedAssetPaths;
		private Vector2 _scrollPosition;
		private bool _isScanning = false;

		[MenuItem("Tools/Find Unused Assets")]
		public static void ShowWindow()
		{
			GetWindow<FindUnusedAssetsWindow>("Find Unused Assets");
		}

		private void OnGUI()
		{
			EditorGUILayout.LabelField("This tool scans the project to find assets that are not directly referenced by any other asset.", EditorStyles.wordWrappedLabel);
			EditorGUILayout.Space();

			if (GUILayout.Button("Start Scan", GUILayout.Height(30)))
			{
				ScanProject();
			}

			EditorGUILayout.Space();

			if (_isScanning)
			{
				EditorGUILayout.LabelField("Scanning... Please wait.", EditorStyles.boldLabel);
				return;
			}

			if (_unusedAssetPaths == null) return;

			if (_unusedAssetPaths.Count == 0)
			{
				EditorGUILayout.HelpBox("No unused assets found! Your project is clean.", MessageType.Info);
			}
			else
			{
				EditorGUILayout.LabelField($"Found {_unusedAssetPaths.Count} unused assets:", EditorStyles.boldLabel);

				_scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

				foreach (var path in _unusedAssetPaths)
				{
					if (GUILayout.Button(path, EditorStyles.linkLabel))
					{
						// "Пингуем" ассет в окне Project, чтобы его было легко найти
						EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(path));
					}
				}

				EditorGUILayout.EndScrollView();
			}
		}

		private void ScanProject()
		{
			try
			{
				_isScanning = true;
				_unusedAssetPaths = new List<string>();
				Repaint();

				var allAssetPaths = AssetDatabase.GetAllAssetPaths()
					.Where(path => path.StartsWith("Assets/"))
					.ToList();

				var referenceCounts = allAssetPaths.ToDictionary(path => path, path => 0);

				for (int i = 0; i < allAssetPaths.Count; i++)
				{
					var assetPath = allAssetPaths[i];
					EditorUtility.DisplayProgressBar("Scanning Project Dependencies", $"Processing {assetPath}", (float)i / allAssetPaths.Count);

					var dependencies = AssetDatabase.GetDependencies(assetPath, false);

					foreach (var dependencyPath in dependencies)
					{
						if (dependencyPath == assetPath)
							continue;

						if (referenceCounts.ContainsKey(dependencyPath))
						{
							referenceCounts[dependencyPath]++;
						}
					}
				}

				var buildScenes = new HashSet<string>(EditorBuildSettings.scenes
					.Where(scene => scene.enabled)
					.Select(scene => scene.path));

				foreach (var pair in referenceCounts)
				{
					if (pair.Value == 0)
					{
						var path = pair.Key;

						if (AssetDatabase.IsValidFolder(path))
							continue;

						if (path.EndsWith(".cs"))
							continue;

						if (path.Contains("/Editor/") || path.Contains("/Resources/"))
							continue;

						if (buildScenes.Contains(path))
							continue;
#if UNITY_ADDRESSABLES
                    var guid = AssetDatabase.AssetPathToGUID(path);
                    if (AddressableAssetSettingsDefaultObject.Settings != null &&
                        AddressableAssetSettingsDefaultObject.Settings.FindAssetEntry(guid) != null)
                    {
                        continue;
                    }
#endif

						_unusedAssetPaths.Add(path);
					}
				}
			}
			finally
			{
				EditorUtility.ClearProgressBar();
				_isScanning = false;
				Repaint();
			}

		}
	}
}