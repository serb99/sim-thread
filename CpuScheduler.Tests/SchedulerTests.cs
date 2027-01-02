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

    [Fact]
    public void Run_WhileOneThreadIsBlocked_RunsTheOther()
    {
        var scheduler = new Scheduler(10);
        scheduler.Add(new SimThread("Heavy", 30));
        scheduler.Add(new SimThread("Node", 4, 2, 15));

        var timeline = scheduler.Run();

        Assert.Equal
        (
            new[] { "Heavy", "Node", "Heavy", "Heavy", "Node" },
            timeline.Select(e => e.ThreadName)
        );
        Assert.Equal(SimThreadState.Blocked, timeline[1].State);
        Assert.Equal(34, timeline.Last().EndMs);
    }

    [Fact]
    public void Run_WhenEveryThreadIsBlocked_JumpsToTheNextWakeUp()
    {
        var scheduler = new Scheduler(10);
        scheduler.Add(new SimThread("Node", 4, 2, 15));

        var timeline = scheduler.Run();

        Assert.Equal(2, timeline.Count);
        Assert.Equal(2, timeline[0].EndMs);
        Assert.Equal(17, timeline[1].StartMs);
        Assert.True(timeline[1].Finished);
    }

    [Fact]
    public void Run_WithFairPolicy_RunsTheWokenThreadBeforeHeavyOnes()
    {
        var scheduler = new Scheduler(10, new FairPolicy());
        scheduler.Add(new SimThread("Heavy1", 30));
        scheduler.Add(new SimThread("Heavy2", 30));
        scheduler.Add(new SimThread("Heavy3", 30));
        scheduler.Add(new SimThread("Node", 4, ioAfterMs: 2, ioDurationMs: 15));

        var timeline = scheduler.Run();

        Assert.Equal(52, timeline.Last(e => e.ThreadName == "Node").StartMs);
        Assert.Equal(94, timeline.Last().EndMs);
    }

    [Fact]
    public void FairPolicy_PicksTheThreadWithTheLeastCpuTime()
    {
        var busy = new SimThread("Busy", 30);
        busy.RunFor(10);
        var fresh = new SimThread("Fresh", 30);

        var policy = new FairPolicy();
        policy.Add(busy);
        policy.Add(fresh);

        Assert.Same(fresh, policy.Next());
    }

    [Fact]
    public void FairPolicy_WhenCpuTimeIsEqual_KeepsTheOrderTheyWereAdded()
    {
        var policy = new FairPolicy();
        policy.Add(new SimThread("A", 10));
        policy.Add(new SimThread("B", 10));
        policy.Add(new SimThread("C", 10));

        var order = new[] { policy.Next().Name, policy.Next().Name, policy.Next().Name };

        Assert.Equal(new[] { "A", "B", "C" }, order);
    }
}