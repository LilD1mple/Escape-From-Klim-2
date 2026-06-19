using Cysharp.Threading.Tasks;
using EFK2.Tools.Debugging.Logger.Writer.Interfaces;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text;
using System.Threading;
using UnityEngine;

namespace EFK2.Tools.Debugging.Logger.Writer
{
	public sealed class FileDebugWriter : ILogWriter
	{
		private string _logFilePath;

		private UniTask _writerTask;

		private StreamWriter _streamWriter;
		private CancellationTokenSource _cancellationSource;

		private readonly string _logDirectory;
		private readonly ConcurrentQueue<string> _logQueue = new();

		private const string Delimiter = "-------------------------------------";

		public FileDebugWriter(string logDirectory)
		{
			_logDirectory = logDirectory;
		}

		public bool ShouldSaveToFile { get; set; } = true;

		public void Write(string message, string stackTrace, LogType type)
		{
			if (ShouldSaveToFile == false)
				return;

			var formattedMessage = $"[{DateTime.Now:HH:mm:ss}, {type}] {message}\nStackTrace: {stackTrace}\n{Delimiter}\n";
			_logQueue.Enqueue(formattedMessage);

			InitializeIfNeeded();
		}

		public async UniTask DisposeAsync()
		{
			_cancellationSource?.Cancel();

			if (_writerTask.Status != UniTaskStatus.Succeeded)
			{
				await _writerTask;
			}

			await FlushRemainingLogs();

			_streamWriter?.Close();
			_streamWriter = null;

			if (ShouldSaveToFile == false)
			{
				try
				{
					if (File.Exists(_logFilePath))
					{
						File.Delete(_logFilePath);
					}
				}
				catch (Exception ex)
				{
					Debug.LogError($"[{nameof(FileDebugWriter)}] Не удалось удалить временный лог-файл: {ex.Message}");
				}
			}
		}

		private void InitializeIfNeeded()
		{
			if (_writerTask.Status == UniTaskStatus.Pending)
				return;

			try
			{
				if (Directory.Exists(_logDirectory) == false)
				{
					Directory.CreateDirectory(_logDirectory);
				}

				string fileName = $"log-{DateTime.Now:dd-MM-yyyy-HH-mm-ss}.txt";
				_logFilePath = Path.Combine(_logDirectory, fileName);

				_streamWriter = new StreamWriter(_logFilePath, append: true);

				_cancellationSource = new CancellationTokenSource();
				_writerTask = UniTask.RunOnThreadPool(() => LogWriterLoop(_cancellationSource.Token));
			}
			catch (Exception ex)
			{
				Debug.LogError($"[{nameof(FileDebugWriter)}] Не удалось создать лог-файл: {ex.Message}");
				ShouldSaveToFile = false;
			}
		}

		private async UniTask LogWriterLoop(CancellationToken token)
		{
			var sb = new StringBuilder();

			while (token.IsCancellationRequested == false)
			{
				while (_logQueue.TryDequeue(out var message))
				{
					sb.Append(message);
				}

				await WriteToFileAsync(sb);

				await UniTask.Delay(100, cancellationToken: token);
			}
		}

		private async UniTask FlushRemainingLogs()
		{
			var sb = new StringBuilder();

			while (_logQueue.TryDequeue(out var message))
			{
				sb.Append(message);
			}

			await WriteToFileAsync(sb);
		}

		private async UniTask WriteToFileAsync(StringBuilder stringBuilder)
		{
			if (stringBuilder.Length > 0 && _streamWriter != null)
			{
				await _streamWriter.WriteAsync(stringBuilder.ToString());
				stringBuilder.Clear();
			}
		}
	}
}
