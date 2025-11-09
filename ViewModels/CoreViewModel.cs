using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SchedulerProject.ViewModels;

public partial class CoreViewModel : ViewModelBase
{
    [ObservableProperty] private string _coreID;
    [ObservableProperty] private TaskViewModel? _currentTask;

    private int _elapsedTime;
    private const int RoundRobinTime = 2; 

    public event EventHandler<TaskArgs> OnTaskFinished;
    public event EventHandler<TaskArgs> OnTaskWaitingIO;

    public bool HasTask() => CurrentTask != null;

    public void ExecuteTask()
    {
        if (CurrentTask == null)
            return;
        
        if (CurrentTask.RequiresIO && CurrentTask.InputOutputTick == CurrentTask.ElapsedTime)
        {
            OnTaskWaitingIO?.Invoke(this, new TaskArgs { Task = CurrentTask });
            _elapsedTime = 0;
        }
        
        if (_elapsedTime >= RoundRobinTime)
        {
            OnTaskFinished?.Invoke(this, new TaskArgs { Task = CurrentTask });
            _elapsedTime = 0;
        }

        if (CurrentTask == null)
            return;

        CurrentTask.ElapsedTime += 1;
        _elapsedTime += 1;
    }
}

public class TaskArgs : EventArgs
{
    public TaskViewModel Task { get; set; }
}