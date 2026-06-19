using System.Threading;

namespace EFK2.Core.Events
{
	public record UniqueId
	{
		private static long _currentId = 0;

		public UniqueId()
		{
			Id = Interlocked.Increment(ref _currentId);
		}

		public long Id { get; }

		public static implicit operator string(UniqueId uniqueId) => uniqueId.Id.ToString();

		public static implicit operator long(UniqueId uniqueId) => uniqueId.Id;
	}
}