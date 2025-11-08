using System;

namespace SchedulerProject.Models;

public class CPU
{
    // What is the maximum time a process is allowed to take up before the interrupt is sent to switch to new process
    private const int MaxTimeInExecution = 2;
    
    public CPUTask? CurrentTask { get; set; }

    public event EventHandler<TaskEventArgs> OnNewTaskRequested;
    public event EventHandler<TaskEventArgs> OnTaskFinished;

    private uint _timeInExecution;

    public void ExecuteTask()
    {
        if (OnNewTaskRequested == null || OnTaskFinished == null)
            throw new Exception("No Scheduler listening to CPU");
        if (_timeInExecution >= MaxTimeInExecution || CurrentTask == null)
        {
            OnNewTaskRequested.Invoke(this, new TaskEventArgs { CurrentTask = CurrentTask });
            _timeInExecution = 0;
        }

        if (CurrentTask == null)
            return;

        CurrentTask.TimeRequiredSeconds -= 1;
        _timeInExecution += 1;
        
        Console.WriteLine($"Executing task {CurrentTask.Id} - Time Left: {CurrentTask.TimeRequiredSeconds} - Time in Execution: {_timeInExecution}");

        if (CurrentTask.TimeRequiredSeconds > 0)
            return;
        
        OnTaskFinished.Invoke(this, new TaskEventArgs { CurrentTask = CurrentTask });
        CurrentTask = null;
    }
}

public class TaskEventArgs : EventArgs
{
    public CPUTask? CurrentTask { get; set; }
}