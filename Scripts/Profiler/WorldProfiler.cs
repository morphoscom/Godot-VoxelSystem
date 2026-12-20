using System.Collections.Generic;
using System.Diagnostics;

namespace Profiler;
public class WorldProfiler
{
	private readonly Dictionary<string, Stopwatch> _stopWatches = new();

	public void StartStopWatch(string name)
	{
		if (_stopWatches.TryGetValue(name, out Stopwatch stopwatch))
		{
			stopwatch.Restart();
		}
		else
		{
			stopwatch = Stopwatch.StartNew();
			_stopWatches.Add(name,stopwatch);
		}
	}

	public void StopStopWatch(string name)
	{
		if (!_stopWatches.TryGetValue(name, out Stopwatch stopwatch))
			return;

		stopwatch.Stop();
	}

	public double GetStopWatchValue(string name)
	{
		if (!_stopWatches.TryGetValue(name, out Stopwatch stopwatch))
			return 0d;

		return stopwatch.Elapsed.TotalMilliseconds;
	}

	public double GetStopWatchValueAndDelete(string name)
	{
		double value;
		if (!_stopWatches.TryGetValue(name, out Stopwatch stopwatch))
			return 0d;

		value = stopwatch.Elapsed.TotalMilliseconds;
		
		_stopWatches.Remove(name);
		
		return value;
	}
}
