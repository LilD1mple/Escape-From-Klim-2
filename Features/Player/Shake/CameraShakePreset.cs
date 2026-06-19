using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZLinq;

namespace EFK2.Features.Player.Shake
{
	[CreateAssetMenu(fileName = "CameraShakePreset", menuName = "Game/Camera/Camera Shake Preset")]
	public class CameraShakePreset : ScriptableObject
	{
		[SerializeField] private List<ShakeProfile> _shakeProfiles;

		public ShakeProfile GetProfile(ShakeIntensity intensity)
		{
			return _shakeProfiles.FirstOrDefault(p => p.Intensity == intensity)
				   ?? _shakeProfiles.AsValueEnumerable().FirstOrDefault();
		}
	}

	[Serializable]
	public sealed class ShakeProfile
	{
		[SerializeField] private ShakeIntensity _shakeIntensity;
		[SerializeField] private float _duration = 0.5f;
		[SerializeField] private float _strength = 1.0f;
		[SerializeField] private float _randomness = 90f;
		[SerializeField] private int _vibrato = 10;

		public float Duration => _duration;
		public float Strength => _strength;
		public float Randomness => _randomness;
		public int Vibrato => _vibrato;
		public ShakeIntensity Intensity => _shakeIntensity;
	}
}
