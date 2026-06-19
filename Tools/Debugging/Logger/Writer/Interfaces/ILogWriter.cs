using Cysharp.Threading.Tasks;
using UnityEngine;

namespace EFK2.Tools.Debugging.Logger.Writer.Interfaces
{
	public interface ILogWriter : IUniTaskAsyncDisposable
	{
		void Write(string message, string stackTrace, LogType type);
	}
}
