using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Spawning.Factory;
using TMPro;
using UnityEngine;
using Zenject;

namespace EFK2.Features.GameFlow.LevelManagment.View
{
	public class WaveStatisticsPresenter : MonoBehaviour
	{
		[Header("Main")]
		[SerializeField] private EnemyFactory _enemyFactory;

		[Header("Info View")]
		[SerializeField] private TMP_Text _waveNumberText;
		[SerializeField] private TMP_Text _remainigEnemiesText;

		[Inject] private readonly ILocalizationService _localizationService;

		private const string WaveTextKey = "WaveText";

		private void OnEnable()
		{
			_enemyFactory.WaveChanged += OnWaveChanged;

			_enemyFactory.EnemiesCountChanged += OnEnemiesCountChanged;
		}

		private void OnDisable()
		{
			_enemyFactory.EnemiesCountChanged -= OnEnemiesCountChanged;

			_enemyFactory.WaveChanged -= OnWaveChanged;
		}

		private void OnWaveChanged(int waveNumber)
		{
			_waveNumberText.text = $"{_localizationService.GetLocalizedValue(WaveTextKey)} {waveNumber}";
		}

		private void OnEnemiesCountChanged(int remainingEnemies)
		{
			_remainigEnemiesText.text = remainingEnemies.ToString();
		}
	}
}