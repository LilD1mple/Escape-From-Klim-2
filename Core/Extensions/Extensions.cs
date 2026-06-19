using EFK2.Core.Providers.Asset.Interfaces;
using EFK2.Features.Audio;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Audio;
using Random = UnityEngine.Random;

namespace EFK2.Core.Extensions
{
	public static class Extensions
	{
		public static T PickRandomElementInCollection<T>(this T[] values)
		{
			return values[Random.Range(0, values.Length)];
		}

		public static T PickRandomElementInCollection<T>(this IReadOnlyList<T> values)
		{
			return values[Random.Range(0, values.Count)];
		}

		public static bool TryFindComponent<T>(this RaycastHit hit, out T component)
		{
			return hit.collider.TryGetComponent(out component);
		}

		public static bool CheckAssetReferenceForNotNull(this AssetReference assetReference)
		{
			return assetReference != null && assetReference.RuntimeKeyIsValid();
		}

		public static bool ValidateAsset<T>(this AssetReference asset, IAssetLoader<T> assetLoader) where T : UnityEngine.Object
		{
			return CheckAssetReferenceForNotNull(asset) && assetLoader.IsAssetLoaded(asset.AssetGUID);
		}

		public static bool ValidateAsset<T>(this string key, IAssetLoader<T> assetLoader) where T : UnityEngine.Object
		{
			return assetLoader.IsAssetLoaded(key) && IsAssetKeyValid(key);
		}

		public static AudioMixerGroup GetAudioGroup(this AudioMixer asset, AudioGroup mixerGroup)
		{
			string groupName = mixerGroup.ToString();

			var foundGroups = asset.FindMatchingGroups(groupName);

			return foundGroups.Length > 0 ? foundGroups[0] : null;
		}

		public static void CompareByTernaryOperation(this bool condition, Action trueCompare, Action falseCompare)
		{
			if (condition)
				trueCompare.Invoke();
			else
				falseCompare.Invoke();
		}

		private static bool IsAssetKeyValid(string key)
		{
			foreach (var locator in Addressables.ResourceLocators)
			{
				if (locator.Locate(key, typeof(object), out var locations))
				{
					return true;
				}
			}

			return false;
		}
	}
}
