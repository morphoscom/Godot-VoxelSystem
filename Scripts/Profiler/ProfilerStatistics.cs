using Godot;
using System;

namespace Profiler;

public class ProfilerStatistics
{
	public double TotalTime => _totalTime;
	public double MinTime => _count > 0 ? _minTime : 0d;
	public double MaxTime => _maxTime;
	public int Count => _count;
	public double AverageTime => _count > 0 ? _totalTime / _count : 0;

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
	}
}
