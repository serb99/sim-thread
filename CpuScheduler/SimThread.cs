namespace CpuScheduler;

public enum SimThreadState { Ready, Running, Blocked, Finished }

public class SimThread
{
    public string Name { get; }
    public int RemainingMs { get; private set; }
    public SimThreadState State { get; set; }
    public int CpuTimeMs { get; private set; }
    private readonly int _ioDurationMs;
    private int _msUntilIo; // CPU time left before the I/O starts
    private bool _ioPending; // true until the I/O has started
    public int WakeAtMs { get; private set; }
    public bool NeedsIo => _ioPending && _msUntilIo == 0;

    public SimThread(string name, int remainingMs, int ioAfterMs = 0, int ioDurationMs = 0)
    {
        if (remainingMs <= 0)
        {
            throw new AbandonedMutexException("Thread must have a positive remaining time.");
        }

        if (ioDurationMs < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ioDurationMs), "I/O duration can't be negative.");
        }
        
        if (ioDurationMs > 0 && (ioAfterMs <= 0 || ioAfterMs >= remainingMs))
        {
            throw new ArgumentOutOfRangeException(nameof(ioAfterMs), "I/O must start partway through the work.");
        }

        Name = name;
        RemainingMs = remainingMs;
        State = SimThreadState.Ready;

        _ioDurationMs = ioDurationMs;
        _msUntilIo = ioAfterMs;
        _ioPending = ioDurationMs > 0;
    }

    public int RunFor(int sliceMs)
    {
        int ranMs = Math.Min(sliceMs, RemainingMs);

        if (_ioPending)
        {
            ranMs = Math.Min(ranMs, _msUntilIo);
            _msUntilIo -= ranMs;
        }

        RemainingMs -= ranMs;
        CpuTimeMs += ranMs;
        
        return ranMs;
    }

    public void StartIo(int nowMs)
    {
        State = SimThreadState.Blocked;
        WakeAtMs = nowMs + _ioDurationMs;
        _ioPending = false;
    }
}