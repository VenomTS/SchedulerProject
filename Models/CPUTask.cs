namespace SchedulerProject.Models;

public class CPUTask
{
    public int Id { get; set; }
    public State State { get; set; }
    public int TimeRequiredSeconds { get; set; }
    public int OptimalThreadCount { get; set; }
    public bool RequiresIOOperation { get; set; }
    public bool ReceivedIOOperation { get; set; }

    public CPUTask(int id, int timeRequiredSeconds, int optimalThreadCount, bool requiresIOOperation)
    {
        Id = id;
        State = State.NEW;
        TimeRequiredSeconds = timeRequiredSeconds;
        OptimalThreadCount = optimalThreadCount;
        RequiresIOOperation = requiresIOOperation;
        ReceivedIOOperation = false;
    }

    public override string ToString()
    {
        return $"ID: {Id}";
    }
}

public enum State
{
    NEW,
    READY,
    RUNNING,
    WAITING,
    TERMINATED,
}