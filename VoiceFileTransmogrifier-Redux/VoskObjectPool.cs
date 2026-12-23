using System;
using System.Collections.Concurrent;

namespace VoiceFileTransmogrifier_Redux
{
	public class VoskObjectPool<TVoskRecognizer>
	{
		private readonly ConcurrentBag<TVoskRecognizer?> _objects;
		private readonly Func<TVoskRecognizer> _objectGenerator;

		public VoskObjectPool(Func<TVoskRecognizer> objectGenerator)
		{
			_objectGenerator = objectGenerator ?? throw new ArgumentNullException(nameof(objectGenerator));
			_objects = new ConcurrentBag<TVoskRecognizer?>();
		}

		public TVoskRecognizer? Get() => _objects.TryTake(out var item) ? item : _objectGenerator();

		public void Return(TVoskRecognizer? item) => _objects.Add(item);
	}
}