using System.Collections.Generic;
using System.Diagnostics;
using Godot;
using GodotAdvancedLogger.addons.godot_advanced_logger.core.ui;

namespace Profiler;
public static class WorldProfiler
{
	private static readonly Dictionary<string, Stopwatch> _stopWatches = new();
	private static readonly Dictionary<string, ProfilerStatistics> _statistics = new();
	private static bool isDrawDebug = true;

	public static void StartStopWatch(string name)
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

	public static void StopStopWatch(string name)
	{
		if (!_stopWatches.TryGetValue(name, out Stopwatch stopwatch))
			return;

		stopwatch.Stop();

		if (!_statistics.TryGetValue(name,out ProfilerStatistics statistic))
			return;

		statistic.AddMeasurement(stopwatch.Elapsed.TotalMilliseconds);
	}
	
	public static double GetTotalTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.TotalTime;
	}

	public static double GetMinTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.MinTime;
	}

	public static double GetMaxTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.MaxTime;
	}

	public static double GetAverageTime(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0d;

		return statistic.AverageTime;
	}

	public static int GetCount(string name)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0;

		return statistic.Count;
	}

	public static double GetPercentileTime(string name, double percentile)
	{
		if (!_statistics.TryGetValue(name, out ProfilerStatistics statistic))
			return 0;

		return statistic.GetPercentile(percentile);
	}

	public static void DrawDebugOn()
	{
		isDrawDebug = true;
	}

	public static void DrawDebugOff()
	{
		isDrawDebug = false;	
	}

	public static void DrawChunkBox(string name,Vector3I coordinate)
	{
		if (!_stopWatches.TryGetValue(name, out Stopwatch stopwatch) || !isDrawDebug || stopwatch.IsRunning)
			return;

		double totalMS = stopwatch.Elapsed.TotalMilliseconds; 

		Color color = Colors.White;

		if (totalMS <= 2.0D)
		{
			color = Colors.Green;
		}
		else if (totalMS <= 5.0D)
		{
			color = Colors.Yellow;
		}
		else if (totalMS <= 10.0D)
		{
			color = Colors.Orange;
		}
		else
		{
			color = Colors.Red;
		}
		 /*
		DebugDraw3D.DrawBox(ChunkStorage.ConvertToChunkPos(coordinate),	Quaternion.Identity,
							new Vector3(15.9F, 15.9F, 15.9F), color, false, 3.0F);
		*/
	}

	public static void SubscribeToGDLoggerWatch()
	{
		//Column Generation
		DebugScreen.Instance?.Watch("Column Generation | Total (ms)",
			() => WorldProfiler.GetTotalTime("ColumnGeneration").ToString("F2"));

		DebugScreen.Instance?.Watch("Column Generation | Min (ms)",
			() => WorldProfiler.GetMinTime("ColumnGeneration").ToString("F2"));

		DebugScreen.Instance?.Watch("Column Generation | Max (ms)",
			() => WorldProfiler.GetMaxTime("ColumnGeneration").ToString("F2"));

		DebugScreen.Instance?.Watch("Column Generation | Average (ms)",
			() => WorldProfiler.GetAverageTime("ColumnGeneration").ToString("F2"));
			
		DebugScreen.Instance?.Watch("Column Generation | P95 (ms)",
			() => WorldProfiler.GetPercentileTime("ColumnGeneration", 95).ToString("F2"));

		DebugScreen.Instance?.Watch("Column Generation | Count",
			() => WorldProfiler.GetCount("ColumnGeneration").ToString("F2"));

		//Column Renderer
		DebugScreen.Instance?.Watch("Column Renderer | Total (ms)",
			() => WorldProfiler.GetTotalTime("ColumnRenderer").ToString("F2"));

		DebugScreen.Instance?.Watch("Column Renderer | Min (ms)",
			() => WorldProfiler.GetMinTime("ColumnRenderer").ToString("F2"));

		DebugScreen.Instance?.Watch("Column Renderer | Max (ms)",
			() => WorldProfiler.GetMaxTime("ColumnRenderer").ToString("F2"));

		DebugScreen.Instance?.Watch("Column Renderer | Average (ms)",
			() => WorldProfiler.GetAverageTime("ColumnRenderer").ToString("F2"));
			
		DebugScreen.Instance?.Watch("Column Renderer | P95 (ms)",
			() => WorldProfiler.GetPercentileTime("ColumnRenderer", 95).ToString("F2"));

		DebugScreen.Instance?.Watch("Column Renderer | Count",
			() => WorldProfiler.GetCount("ColumnRenderer").ToString("F2"));
	}
	/*
	public static void AddChunkTrackerConsoleComands(ChunkTracker chunkTracker)
	{
		DebugConsole.Register(
			"chunk_tracker_start",
			args =>
			{
				chunkTracker.Start();
				return "ChunkTracker started.";
			},
			"Stops ChunkTracker",
			"chunk_tracker_start"
		);

		DebugConsole.Register(
			"chunk_tracker_stop",
			args =>
			{
				chunkTracker.Stop();
				return "ChunkTracker stopped.";
			},
			"Stops ChunkTracker",
			"chunk_tracker_stop"
		);
	}
	*/

	public static void AddWorldProfilerConsoleComands()
	{
		DebugConsole.Register(
			"draw_debug_on",
			args =>
			{
				WorldProfiler.DrawDebugOn();
				return "draw_debug_3d is on.";
			},
			"Draw Debug 3D On",
			"draw_debug_on"
		);

		DebugConsole.Register(
			"draw_debug_off",
			args =>
			{
				WorldProfiler.DrawDebugOff();
				return "draw_debug_3d is off.";
			},
			"Draw Debug 3D Off",
			"draw_debug_off"
		);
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
