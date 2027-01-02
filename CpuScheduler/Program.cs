namespace CpuScheduler;

class Program
{
    static void Main()
    {
        RunDemo("Round robin", new RoundRobinPolicy());
        RunDemo("Fair", new FairPolicy());
    }

    static void RunDemo(string title, ISchedulingPolicy policy)
    {
        var scheduler = new Scheduler(10, policy);
        scheduler.Add(new SimThread("Heavy1", 30));
        scheduler.Add(new SimThread("Heavy2", 30));
        scheduler.Add(new SimThread("Heavy3", 30));
        scheduler.Add(new SimThread("Node", 4, ioAfterMs: 2, ioDurationMs: 15));

        Console.WriteLine($"--- {title} ---");
        foreach (var entry in scheduler.Run())
            Console.WriteLine($"{entry.StartMs,3}-{entry.EndMs,-3} {entry.ThreadName,-7} {entry.State}");
        Console.WriteLine();
    }
}
