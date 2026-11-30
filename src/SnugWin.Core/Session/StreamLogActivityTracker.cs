using System;

namespace SnugWin.Core.Session;

/// <summary>
/// Tracks GameViewerServer streamer log byte growth to distinguish active remote streaming
/// from idle/post-disconnect control sockets or single isolated heartbeat flushes.
/// </summary>
public sealed class StreamLogActivityTracker
{
    /// UU 的推流日志在空闲（人没操作手机）时字节增长会从 2–3 秒拉长到 8–10 秒；
    /// 原来的 3s/2s 判据在空闲期恒为 false，会话被误判断开并撤掉虚拟屏。
    /// 15s 覆盖空闲心跳，又短到日志真正停止时能在 15 秒内收敛。
    public static readonly TimeSpan AdvancePairMaxGap = TimeSpan.FromSeconds(15.0);
    public static readonly TimeSpan ActiveHoldWindow = TimeSpan.FromSeconds(15.0);

    private int? _serverPid;
    private long? _lastBytes;
    private DateTimeOffset _lastReadAt;
    private DateTimeOffset? _lastAdvance;
    private bool _continuous;

    public void Reset()
    {
        _serverPid = null;
        _lastBytes = null;
        _lastReadAt = default;
        _lastAdvance = null;
        _continuous = false;
    }

    public bool? Observe(int? serverPid, long? totalBytes, bool logFilesExist, DateTimeOffset now, bool wasConnected = false)
    {
        if (serverPid is null || !logFilesExist || totalBytes is not { } bytes)
        {
            Reset();
            return serverPid is null ? false : null;
        }

        if (serverPid != _serverPid || bytes < _lastBytes || now < _lastReadAt)
            Reset();
        _serverPid = serverPid;
        return ObserveBytes(bytes, now, wasConnected);
    }

    private bool? ObserveBytes(long bytes, DateTimeOffset now, bool wasConnected)
    {
        var previous = _lastBytes;
        var sampleGap = now - _lastReadAt;
        _lastBytes = bytes;
        _lastReadAt = now;
        if (previous is null || bytes == previous)
            return _continuous && now - _lastAdvance < ActiveHoldWindow;

        if (sampleGap > AdvancePairMaxGap)
        {
            // Growth somewhere in a missed interval can sustain a connection, but cannot prove a new one.
            _continuous = wasConnected;
            _lastAdvance = wasConnected ? now : null;
            return wasConnected ? true : null;
        }

        _continuous = _lastAdvance is { } last && now - last <= AdvancePairMaxGap;
        _lastAdvance = now;
        return _continuous;
    }
}
