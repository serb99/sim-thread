namespace CpuScheduler;

public enum SimThreadState { Ready, Running, Finished }

public class SimThread
{
    public string Name { get; }
    public int RemainingMs { get; private set; }
    public SimThreadState State { get; set; }

    public SimThread(string name, int remainingMs)
    {
        if (remainingMs <= 0)
        {
            throw new AbandonedMutexException("Thread must have a positive remaining time.");
        }

        Name = name;
        RemainingMs = remainingMs;
        State = SimThreadState.Ready;
    }

    public int RunFor(int sliceMs)
    {
        int ranMs = Math.Min(sliceMs, RemainingMs);
        RemainingMs -= ranMs;
        return ranMs;
    }
}