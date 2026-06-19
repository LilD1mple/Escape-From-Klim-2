using EFK2.Features.Audio.Interfaces;
using EFK2.Features.GameFlow.GameBootstrap.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.GameFlow.GameBootstrap
{
	public class GameBootstrapTrigger : MonoBehaviour
	{
		private IGameBootstrapper _gameBootstrapper;
		private IMusicService _musicService;

		private const float ResetMusicDuration = 3f;

		[Inject]
		public void Construct(IGameBootstrapper gameBootstrapper, IMusicService musicService)
		{
			_gameBootstrapper = gameBootstrapper;
			_musicService = musicService;
		}

		public void LoadScene(string difficultName)
		{
			_musicService.ResetMusic(ResetMusicDuration);

			_gameBootstrapper.BootstrapNewGame(difficultName);
		}
	}
}
