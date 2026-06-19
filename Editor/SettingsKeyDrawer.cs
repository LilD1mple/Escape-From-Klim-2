using EFK2.Features.Settings;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace EFK2.EditorTools.Drawers
{
	[CustomPropertyDrawer(typeof(SettingsKeysAttribute))]
	public class SettingsKeyDrawer : PropertyDrawer
	{
		private static string[] _cachedKeys;

		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			if (property.propertyType != SerializedPropertyType.String)
			{
				EditorGUI.HelpBox(position, "Атрибут [SettingsKey] можно использовать только для строковых полей.", MessageType.Error);
				return;
			}

			if (_cachedKeys == null)
				_cachedKeys = GetAllKeysFromSettings();

			string currentKey = property.stringValue;
			int currentIndex = -1;

			if (string.IsNullOrEmpty(currentKey))
			{
				currentIndex = 0;
			}
			else
			{
				for (int i = 0; i < _cachedKeys.Length; i++)
				{
					if (_cachedKeys[i] == currentKey)
					{
						currentIndex = i;
						break;
					}
				}
			}

			if (currentIndex == -1)
				currentIndex = 0;

			EditorGUI.BeginChangeCheck();

			int newIndex = EditorGUI.Popup(position, label.text, currentIndex, _cachedKeys);

			if (EditorGUI.EndChangeCheck())
				property.stringValue = _cachedKeys[newIndex];
		}

		private string[] GetAllKeysFromSettings()
		{
			return typeof(SettingsKeys)
				.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
				.Where(field => field.IsLiteral && !field.IsInitOnly && field.FieldType == typeof(string))
				.Select(field => (string)field.GetRawConstantValue())
				.ToArray();
		}
	}
}
