namespace CpuScheduler;

class Program
{
    static void Main()
    {
        Scheduler scheduler = new Scheduler(10);

        scheduler.Add(new SimThread("Thread A", 25));
        scheduler.Add(new SimThread("Thread B", 15));
        scheduler.Add(new SimThread("Thread C", 30));

        List<TimelineEntry> timeline = scheduler.Run();

        foreach (var entry in timeline)
        {
            Console.WriteLine($"{entry.ThreadName} ran from {entry.StartMs}ms to {entry.EndMs}ms. Finished: {entry.Finished}");
        }
    }
}
