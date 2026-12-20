using System;
using System.Collections.Generic;

namespace Profiler;

public class ProfilerStatistics
{
	public double TotalTime => _totalTime;
	public double MinTime => _count > 0 ? _minTime : 0d;
	public double MaxTime => _maxTime;
	public int Count => _count;
	public double AverageTime => _count > 0 ? _totalTime / _count : 0;

	private readonly List<double> _measurements = new();
	private double _totalTime = 0;
    private double _minTime = double.MaxValue;
    private double _maxTime = 0;
    private int _count;

	public void AddMeasurement(double time)
	{
		_totalTime += time;
		_minTime = Math.Min(_minTime, time);
		_maxTime = Math.Max(_maxTime, time);
		_count += 1;
		
		_measurements.Add(time);
	}

	public double GetPercentile(double percentile)
	{
		if (_count == 0 || percentile < 1 || percentile > 100)
			return 0d;

		List<double> measurements = new(_measurements);

		measurements.Sort();
		int index = (int)Math.Ceiling(percentile / 100 * measurements.Count) - 1;

		return measurements[index];
	}
}
