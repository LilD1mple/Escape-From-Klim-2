using EFK2.Core.Extensions;
using EFK2.Features.Progression;
using EFK2.Features.Progression.Provider;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Progression
{
	public class SaveLoadMenuInstaller : MonoInstaller
	{
		[Header("Source")]
		[SerializeField] private AssetReferenceGameObject _savedProgressRowReference;

		[Header("View")]
		[SerializeField] private Button _progressWindowCloseButton;
		[SerializeField] private Transform _content;

		[Header("Callbacks")]
		[SerializeField] private UnityEvent _progressLoadCallback;

		public override void InstallBindings()
		{
			BindProggressView();

			BindRowFactory();

			BindSpriteProvider();

			BindProgressPresenter();
		}

		private void BindRowFactory()
		{
			Container.BindInterfacesAndSelfToSingleLazyWithArguments<SavedProgressRowFactory>(_savedProgressRowReference);
		}

		private void BindProggressView()
		{
			Container.BindInterfacesAndSelfToSingleLazyWithArguments<ProgressLoadView>(_progressWindowCloseButton, _content, _progressLoadCallback);
		}

		private void BindSpriteProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<ProgressSpiteProvider>();
		}

		private void BindProgressPresenter()
		{
			Container.BindInterfacesAndSelfToSingleLazy<ProgressLoadPresenter>();
		}
	}
}
