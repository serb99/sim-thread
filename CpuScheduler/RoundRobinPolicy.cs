namespace CpuScheduler;

public class RoundRobinPolicy : ISchedulingPolicy
{
    private readonly Queue<SimThread> _queue = new();

    public int Count => _queue.Count;

    public void Add(SimThread thread)
    {
        _queue.Enqueue(thread);
    }

    public SimThread Next()
    {
        if (_queue.Count == 0)
        {
            throw new InvalidOperationException("No threads are ready to run.");
        }

        return _queue.Dequeue();
    }
}