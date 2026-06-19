using Cysharp.Threading.Tasks;
using DG.Tweening;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Player.Shake.Intefaces;
using EFK2.Features.Player.Shake.Provider.Interfaces;
using EFK2.Features.Player.Shake.Registry.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Shake
{
	public sealed class CameraShakeService : ICameraShakeService, ICurrentCameraRegistry, IAsyncInitializable, IDisposable
	{
		private Camera _currentCamera;
		private CameraShakePreset _loadedPreset;

		private Tween _currentShakeTween;

		private readonly AssetReferenceT<CameraShakePreset> _presetReference;

		private readonly IShakePresetLoader _shakePresetLoader;
		private readonly IShakePresetReleaser _shakePresetReleaser;

		[Inject]
		public CameraShakeService(IShakePresetLoader shakePresetLoader, IShakePresetReleaser shakePresetReleaser, AssetReferenceT<CameraShakePreset> presetReference)
		{
			_shakePresetLoader = shakePresetLoader;
			_shakePresetReleaser = shakePresetReleaser;
			_presetReference = presetReference;
		}

		public async UniTask InitializeAsync()
		{
			await LoadShakePresetAsync();
		}

		public void Register(Camera camera)
		{
			_currentCamera = camera;
		}

		public void Unregister()
		{
			_currentCamera = null;
		}

		public void Dispose()
		{
			_shakePresetReleaser.ReleaseCurrentPreset();
		}

		public void Shake(ShakeIntensity intensity)
		{
			if (_currentCamera == null || _loadedPreset == null)
				return;

			var profile = _loadedPreset.GetProfile(intensity);

			if (profile == null)
				return;

			if (_currentShakeTween != null && _currentShakeTween.IsActive())
			{
				_currentShakeTween.Kill();
			}

			_currentShakeTween = _currentCamera.DOShakePosition(profile.Duration, profile.Strength, profile.Vibrato, profile.Randomness);
		}

		private async UniTask LoadShakePresetAsync()
		{
			_loadedPreset = await _shakePresetLoader.LoadPresetAsync(_presetReference);

			if (_loadedPreset == null)
			{
				Debug.LogError($"[{nameof(CameraShakeService)}] Не удалось загрузить пресет для тряски камеры!");
			}
		}
	}
}
