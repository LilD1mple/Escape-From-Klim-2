using EFK2.Core.Extensions;
using EFK2.Core.Localization;
using EFK2.Core.Providers.Asset;
using EFK2.Core.Providers.Asset.Factory;
using EFK2.Features.Audio;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Data.Character;
using EFK2.Features.Difficulties.Data;
using EFK2.Features.GameFlow.LevelManagment;
using EFK2.Features.Player;
using EFK2.Features.Player.Buff.Data;
using EFK2.Features.Player.Buff.Data.Effects;
using EFK2.Features.Player.Shake;
using EFK2.Features.Spawning.Pooling;
using EFK2.Features.UI.HUD.ScreenEffect.Data;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class AssetProviderInstaller : MonoInstaller
	{
		[Header("System Types")]
		[SerializeField] private int _audioClipCacheCapacity;
		[SerializeField] private int _gameObjectCacheCapacity;
		[SerializeField] private int _spriteSceneCacheCapacity;
		[SerializeField] private int _volumeProfileCacheCapacity;
		[SerializeField] private int _audioMixerCacheCapacity;

		[Header("SO Types")]
		[SerializeField] private int _difficultCacheCapacity;
		[SerializeField] private int _playerConfigurationCacheCapacity;
		[SerializeField] private int _localizationTableCacheCapacity;
		[SerializeField] private int _musicPlaylistCacheCapacity;
		[SerializeField] private int _dialogSceneCacheCapacity;
		[SerializeField] private int _speakerCacheCapacity;
		[SerializeField] private int _abilityEffectCacheCapacity;
		[SerializeField] private int _abilityDefinitionCacheCapacity;
		[SerializeField] private int _cameraShakePresetCacheCapacity;
		[SerializeField] private int _poolPresetCacheCapacity;
		[SerializeField] private int _attackWaveCacheCapacity;
		[SerializeField] private int _screenSpaceEffectCacheCapacity;

		public override void InstallBindings()
		{
			BindAssetsProvider();

			BindProvidersFactory();
		}

		private void BindAssetsProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<AudioClip>>(_audioClipCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<GameObject>>(_gameObjectCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<Sprite>>(_spriteSceneCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<AudioMixer>>(_audioMixerCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<VolumeProfile>>(_volumeProfileCacheCapacity);

			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<DifficultLevelConfiguration>>(_difficultCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<PlayerConfiguration>>(_playerConfigurationCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<LocalizationTable>>(_localizationTableCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<MusicPlaylist>>(_musicPlaylistCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<DialogScene>>(_dialogSceneCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<Speaker>>(_speakerCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<AbilityEffect>>(_abilityEffectCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<AbilityDefinition>>(_abilityDefinitionCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<CameraShakePreset>>(_cameraShakePresetCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<PoolPreset>>(_poolPresetCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<AttackWave>>(_attackWaveCacheCapacity);
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableAssetProvider<ScreenSpaceEffectDefinition>>(_screenSpaceEffectCacheCapacity);
		}

		private void BindProvidersFactory()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AssetProviderFactory>();
		}
	}
}
