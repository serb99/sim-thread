namespace CpuScheduler;

public interface ISchedulingPolicy
{
    int Count { get; }
    void Add(SimThread thread);
    SimThread Next(); // removes and returns the thread that should run
}