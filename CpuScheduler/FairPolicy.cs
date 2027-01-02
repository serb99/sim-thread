namespace CpuScheduler;

public class FairPolicy : ISchedulingPolicy
{
    private readonly List<SimThread> _threads = new();

    public int Count => _threads.Count;

    public void Add(SimThread thread)
    {
        _threads.Add(thread);
    }

    public SimThread Next()
    {
        if (_threads.Count == 0)
        {
            throw new InvalidOperationException("No threads are ready to run.");
        }

        var thread = _threads.MinBy(t => t.CpuTimeMs)!;
        _threads.Remove(thread);
        return thread;
    }
}