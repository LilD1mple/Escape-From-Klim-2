using EFK2.Features.Dialogs.Data;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Scenes.Registry
{
	public class DialogDefinitionRegistry : MonoBehaviour
	{
		[SerializeField] private List<AfterDialogTransitionMapping> _dialogDefinitions;

		public AfterDialogTransitionMapping GetDialogByIndex(int index)
		{
			return _dialogDefinitions[index];
		}
	}

	[Serializable]
	public sealed class AfterDialogTransitionMapping
	{
		[SerializeField] private DialogDefinition _dialogDefinition;
		[SerializeField] private AssetReference _nextSceneReference;

		public DialogDefinition DialogDefinition => _dialogDefinition;
		public AssetReference NextSceneReference => _nextSceneReference;
	}
}
