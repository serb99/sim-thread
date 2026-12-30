namespace CpuScheduler.Tests;

public class SchedulerTests
{
    [Fact]
    public void Run_SharesTheCpuInRoundRobinOrder()
    {
        var scheduler = new Scheduler(10);
        scheduler.Add(new SimThread("A", 25));
        scheduler.Add(new SimThread("B", 10));
        scheduler.Add(new SimThread("C", 15));

        var timeline = scheduler.Run();

        Assert.Equal
        (
            new[] { "A", "B", "C", "A", "C", "A"}, 
            timeline.Select(e => e.ThreadName)
        );

        Assert.Equal(50, timeline.Last().EndMs);
    }

    [Fact]
    public void Run_WithSliceLongerThanEveryThread_RunsEachThreadOnce()
    {
        var scheduler = new Scheduler(35);
        scheduler.Add(new SimThread("A", 25));
        scheduler.Add(new SimThread("B", 10));
        scheduler.Add(new SimThread("C", 15));

        var timeline = scheduler.Run();

        Assert.Equal
        (
            new[] { "A", "B", "C" },
            timeline.Select(e => e.ThreadName)
        );

        Assert.All(timeline, e => Assert.True(e.Finished));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Constructor_WithInvalidSlice_Throws(int sliceMs)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Scheduler(sliceMs));
    }
}
