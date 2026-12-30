namespace CpuScheduler;

class Program
{
    static void Main()
    {
        var scheduler = new Scheduler(10);

        scheduler.Add(new SimThread("Heavy", 30));
        scheduler.Add(new SimThread("Node", 4, ioAfterMs: 2, ioDurationMs: 15));

        var timeline = scheduler.Run();

        foreach (var entry in timeline)
        {
            Console.WriteLine($"{entry.StartMs,3}-{entry.EndMs,-3} {entry.ThreadName,-6} {entry.State}");
        }
    }
}
