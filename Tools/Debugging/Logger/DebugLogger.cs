using Cysharp.Threading.Tasks;
using EFK2.Tools.Debugging.Logger.Writer.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using ILogger = EFK2.Tools.Debugging.Logger.Interfaces.ILogger;

namespace EFK2.Tools.Debugging.Logger
{
	public sealed class DebugLogger : ILogger, IInitializable, IUniTaskAsyncDisposable
	{
		private readonly List<ILogWriter> _logWriters;

		[Inject]
		public DebugLogger(List<ILogWriter> logWriters)
		{
			_logWriters = logWriters;
		}

		public void Initialize()
		{
			Application.logMessageReceivedThreaded += OnLogMessageReceived;
		}

		public async UniTask DisposeAsync()
		{
			var disposeTasks = new List<UniTask>();

			for (int i = 0; i < _logWriters.Count; i++)
			{
				disposeTasks.Add(_logWriters[i].DisposeAsync());
			}

			await UniTask.WhenAll(disposeTasks);
		}

		private void OnLogMessageReceived(string message, string stackTrace, LogType type)
		{
			for (int i = 0; i < _logWriters.Count; i++)
			{
				_logWriters[i].Write(message, stackTrace, type);
			}
		}
	}
}