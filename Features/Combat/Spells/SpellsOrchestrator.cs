using EFK2.Features.Combat.Spells.View;
using EFK2.Features.Difficulties.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.Combat.Spells
{
	public class SpellsOrchestrator : MonoBehaviour
	{
		[SerializeField] private List<SpellData> _spells;

		private bool _isSpecialSkillsEnabled;

		[Inject]
		public void Construct(IDifficultService difficultService)
		{
			_isSpecialSkillsEnabled = difficultService.DifficultConfiguration.EnableSpecialSkills;
		}

		private void Awake()
		{
			if (_isSpecialSkillsEnabled == false)
			{
				DeactivateSpells();
			}
		}

		private void OnEnable()
		{
			if (_isSpecialSkillsEnabled == false)
				return;

			for (int i = 0; i < _spells.Count; i++)
			{
				_spells[i].SpellPresenter.Activate();
				_spells[i].SpellView.Activate();
			}
		}

		private void OnDisable()
		{
			if (_isSpecialSkillsEnabled == false)
				return;

			for (int i = 0; i < _spells.Count; i++)
			{
				_spells[i].SpellPresenter.Deactivate();
				_spells[i].SpellView.Deactivate();
			}
		}

		private void DeactivateSpells()
		{
			for (int i = 0; i < _spells.Count; i++)
			{
				_spells[i].SpellView.enabled = false;
				_spells[i].SpellPresenter.enabled = false;
				_spells[i].SpellIcon.gameObject.SetActive(false);
			}
		}
	}

	[Serializable]
	public sealed class SpellData
	{
		[SerializeField] private SpellPresenter _spellPresenter;
		[SerializeField] private SpellView _spellView;
		[SerializeField] private Image _spellIcon;

		public SpellPresenter SpellPresenter => _spellPresenter;
		public SpellView SpellView => _spellView;
		public Image SpellIcon => _spellIcon;
	}
}