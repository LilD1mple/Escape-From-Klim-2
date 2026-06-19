using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Data;
using System;

namespace EFK2.Features.Dialogs.Scenes.Orchestrator.Interfaces
{
	public interface IDialogFlowOrchestrator
	{
		event Action OnSequenceFinished;
		void SkipSequence();
		void Advance();
		void StartSequence(DialogDefinition startDefinition);
		UniTask ReloadCurrentSceneAsync();
	}
}
