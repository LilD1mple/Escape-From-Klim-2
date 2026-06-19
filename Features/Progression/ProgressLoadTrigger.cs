using UnityEngine;
using Zenject;

namespace EFK2.Features.Progression
{
	public class ProgressLoadTrigger : MonoBehaviour
	{
		private ProgressLoadPresenter _progressLoadPresenter;

		[Inject]
		public void Construct(ProgressLoadPresenter progressLoadPresenter)
		{
			_progressLoadPresenter = progressLoadPresenter;
		}

		public void TriggerLoad()
		{
			_progressLoadPresenter.RefreshView();
		}
	}
}
