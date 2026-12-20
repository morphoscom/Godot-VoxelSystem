using System.Collections.Generic;
using System.Diagnostics;

namespace Profiler;
public class WorldProfiler
{
	private readonly Dictionary<string, Stopwatch> _stopWatches = new();
	private readonly Dictionary<string, ProfilerStatistics> _statistics = new();

	public void StartStopWatch(string name)
	{
		if (_stopWatches.TryGetValue(name, out Stopwatch stopwatch))
		{
			stopwatch.Restart();
		}
		else
		{
			if (!_statistics.TryGetValue(name, out ProfilerStatistics statistics))
			{
				_statistics.Add(name, new ProfilerStatistics());	
			}

			stopwatch = Stopwatch.StartNew();
			_stopWatches.Add(name,stopwatch);
		}
	}

	public void StopStopWatch(string name)
	{
		if (!_stopWatches.TryGetValue(name, out Stopwatch stopwatch))
			return;

		stopwatch.Stop();

		if (!_statistics.TryGetValue(name,out ProfilerStatistics statistic))
			return;

		statistic.AddMeasurement(stopwatch.Elapsed.TotalMilliseconds);
	}
	
	public double GetTotalTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.TotalTime;
	}

	public double GetMinTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.MinTime;
	}

	public double GetMaxTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.MaxTime;
	}

	public double GetAverageTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.AverageTime;
	}

	public int GetCount(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0;

		return statistic.Count;
	}

	public double GetPercentileTime(string name, double percentile)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0;

		return statistic.GetPercentile(percentile);
	}

	/*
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
	*/
}
