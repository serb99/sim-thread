namespace CpuScheduler;

public record TimelineEntry(string ThreadName, int StartMs, int EndMs, SimThreadState State)
{
    public bool Finished => State == SimThreadState.Finished;
}

public class Scheduler
{
    private readonly ISchedulingPolicy _ready;
    private readonly List<SimThread> _blocked = new();
    private readonly int _sliceMs;
    private int _clockMs = 0;

    public Scheduler(int sliceMs, ISchedulingPolicy? policy = null)
    {
        if (sliceMs <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sliceMs), "Time slice must be positive.");
        }

        _sliceMs = sliceMs;
        _ready = policy ?? new RoundRobinPolicy();
    }

    public void Add(SimThread thread)
    {
        thread.State = SimThreadState.Ready;
        _ready.Add(thread);
    }

    public List<TimelineEntry> Run()
    {
        var timeline = new List<TimelineEntry>();

        while (_ready.Count > 0 || _blocked.Count > 0)
        {
            WakeThreads();

            if (_ready.Count == 0)
            {
                // If there are no ready threads, we need to advance the clock to the next wake-up time
                _clockMs = _blocked.Min(t => t.WakeAtMs);    
                continue;
            }

            var thread = _ready.Next();
            thread.State = SimThreadState.Running;
            int startMs = _clockMs;
            int ranMs = thread.RunFor(_sliceMs);
            _clockMs += ranMs;

            if (thread.RemainingMs == 0)
            {
                thread.State = SimThreadState.Finished;
            }
            else if (thread.NeedsIo)
            {
                thread.StartIo(_clockMs);
                _blocked.Add(thread);
            }
            else
            {
                Add(thread);
            }
            timeline.Add(new TimelineEntry(thread.Name, startMs, _clockMs, thread.State));
        }
        return timeline;
    }

    private void WakeThreads()
    {
        var awake = _blocked
            .Where(t => t.WakeAtMs <= _clockMs)
            .OrderBy(t => t.WakeAtMs)
            .ToList();
        
        foreach (var thread in awake)
        {
            _blocked.Remove(thread);
            Add(thread);
        }
    }
}