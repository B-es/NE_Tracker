using System;
using System.Diagnostics;

namespace NeTracker;

public sealed class AttemptTimer
{
    private Stopwatch? _watch;
    private int? _frozen;

    public DateTimeOffset? StartedAt { get; private set; }
    public bool Running => _watch is not null;

    public DateTimeOffset Start()
    {
        if (Running) throw new InvalidOperationException("Таймер уже запущен");
        StartedAt = TimeUtil.NowLocal();
        _frozen = null;
        _watch = Stopwatch.StartNew();
        return StartedAt.Value;
    }

    public int Stop()
    {
        if (_watch is null) throw new InvalidOperationException("Таймер не запущен");
        _frozen = (int)Math.Max(0, _watch.Elapsed.TotalSeconds);
        _watch = null;
        return _frozen.Value;
    }

    public void Reset()
    {
        _watch = null;
        _frozen = null;
        StartedAt = null;
    }

    public int DurationS => _frozen ?? (_watch is null ? 0 : (int)Math.Max(0, _watch.Elapsed.TotalSeconds));
    public string Display() => TimeUtil.FormatDuration(DurationS);
}
