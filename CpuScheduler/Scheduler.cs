namespace CpuScheduler;

public record TimelineEntry(string ThreadName, int StartMs, int EndMs, bool Finished);

public class Scheduler
{
    private readonly Queue<SimThread> _readyQueue = new();
    private readonly int _sliceMs;
    private int _clockMs = 0;

    public Scheduler(int sliceMs)
    {
        if (sliceMs <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sliceMs), "Time slice must be positive.");
        }

        _sliceMs = sliceMs;
    }

    public void Add(SimThread thread)
    {
        thread.State = SimThreadState.Ready;
        _readyQueue.Enqueue(thread);
    }

    public List<TimelineEntry> Run()
    {
        var timeline = new List<TimelineEntry>();

        while (_readyQueue.Count > 0)
        {
            var thread = _readyQueue.Dequeue();
            thread.State = SimThreadState.Running;
            int startMs = _clockMs;
            int ranMs = thread.RunFor(_sliceMs);
            _clockMs += ranMs;

            if (thread.RemainingMs == 0)
            {
                thread.State = SimThreadState.Finished;
            }
            else
            {
                Add(thread);
            }
            timeline.Add(new TimelineEntry(thread.Name, startMs, _clockMs, thread.State == SimThreadState.Finished));
        }
        return timeline;
    }
}