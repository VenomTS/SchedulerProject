using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SchedulerProject.ViewModels;

public partial class TaskViewModel : ViewModelBase
{

    [ObservableProperty] private string _processId = string.Empty;
    [ObservableProperty] private int _burstTime;
    [ObservableProperty] private int _elapsedTime;
    [ObservableProperty] private bool _requiresIO;
    [ObservableProperty] private int _inputOutputTick;
    [ObservableProperty] private int _toWait;
    [ObservableProperty] private int _taskPriority;

    public TaskViewModel()
    {
        var random = new Random();
        _toWait = random.Next(2, 6);
    }

    public override string ToString()
    {
        return $"pID: {ProcessId} | Time Required: {BurstTime} | Time Elapsed: {ElapsedTime}";
    }
}