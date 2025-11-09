using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchedulerProject.Models;

namespace SchedulerProject.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{

    [ObservableProperty] private string _burstTime = "1";
    [ObservableProperty] private string _threadCount = "1";
    [ObservableProperty] private bool _requiresIOOperation;

    private bool CanCreateTask()
    {
        var (burstTime, threadCount) = GetTaskData(BurstTime, ThreadCount);
        if (burstTime == null || threadCount == null)
            return false;

        return burstTime is >= 1 && threadCount is >= 1 and <= 16;
    }

    partial void OnBurstTimeChanged(string value) => CreateTaskCommand.NotifyCanExecuteChanged();
    partial void OnThreadCountChanged(string value) => CreateTaskCommand.NotifyCanExecuteChanged();

    public ObservableQueue<TaskViewModel> NewQueue { get; set; } = [];
    public ObservableQueue<TaskViewModel> ReadyQueue { get; set; } = [];
    public ObservableQueue<TaskViewModel> WaitingQueue { get; set; } = [];
    public ObservableQueue<TaskViewModel> TerminatedQueue { get; set; } = [];

    public ObservableCollection<CoreViewModel> Cores { get; set; } = [];

    private readonly List<int> ProcessIds = [];

    [RelayCommand]
    private void SimulateCycle()
    {
        ExecuteTasks();
        NewToReady();
        AssignTasksToCores();
        ProceedWaiting();
    }

    private void ProceedWaiting()
    {
        var task = WaitingQueue.PeekFront();
        if (task == null)
            return;
        task.ToWait -= 1;
        if (task.ToWait > 0) return;
        task.RequiresIO = false;
        ReadyQueue.Enqueue(WaitingQueue.Dequeue()!);
    }

    private void NewToReady()
    {
        while(!NewQueue.IsEmpty())
            ReadyQueue.Enqueue(NewQueue.Dequeue()!);
    }

    private void AssignTasksToCores()
    {
        foreach (var core in Cores)
        {
            if (core.HasTask()) continue;

            var task = GetNextTask();
            
            if (task == null)
                return;

            core.CurrentTask = task;
        }
    }

    private void ExecuteTasks()
    {
        foreach(var core in Cores)
            core.ExecuteTask();
    }

    private TaskViewModel? GetNextTask()
    {
        return ReadyQueue.Dequeue();
    }

    [RelayCommand(CanExecute = nameof(CanCreateTask))]
    private void CreateTask()
    {
        var (burstTime, threadCount) = GetTaskData(BurstTime, ThreadCount);
        if (burstTime == null || threadCount == null)
            throw new Exception("Something went horribly wrong");
        var availableId = GetFirstAvailableProcessId();
        ProcessIds.Add(availableId);
        var random = new Random();
        if (threadCount == 1)
        {
            var task = new TaskViewModel
            {
                ProcessId = availableId.ToString(),
                BurstTime = burstTime.Value,
                RequiresIO = RequiresIOOperation,
                InputOutputTick = random.Next(1, burstTime.Value),
                ElapsedTime = 0,
            };
            NewQueue.Enqueue(task);
        }
        else
        {
            var tasks = new List<TaskViewModel>();

            for (var i = 0; i < threadCount; i++)
                tasks.Add(new TaskViewModel
                {
                    ProcessId = availableId.ToString() + GetChar(i),
                    RequiresIO = RequiresIOOperation,
                    ElapsedTime = 0,
                });

            var currentIndex = 0;

            while (burstTime > 0)
            {
                tasks[currentIndex].BurstTime += 1;
                burstTime -= 1;
                currentIndex = (currentIndex + 1) % threadCount.Value;
            }

            foreach (var task in tasks)
            {
                if (task.RequiresIO)
                    task.InputOutputTick = random.Next(1, task.BurstTime);
                NewQueue.Enqueue(task);
            }
        }

        BurstTime = ThreadCount = "1";
    }

    [RelayCommand]
    private void AddCore()
    {
        var core = new CoreViewModel { CoreID = "Core: " + (Cores.Count + 1) };
        core.OnTaskFinished += CoreOnTaskFinished;
        core.OnTaskWaitingIO += CoreOnTaskWaitingIO;

        Cores.Add(core);
    }

    private void CoreOnTaskWaitingIO(object? sender, TaskArgs e)
    {
        if (sender == null)
            throw new Exception("Horribleeeeee");
        var task = e.Task;
        WaitingQueue.Enqueue(task);
        var core = (CoreViewModel)sender;
        var newTask = GetNextTask();
        core.CurrentTask = newTask;
    }

    private void CoreOnTaskFinished(object? sender, TaskArgs e)
    {
        if (sender == null)
            throw new Exception("Horrible");
        var task = e.Task;
        if (task.BurstTime > task.ElapsedTime)
            ReadyQueue.Enqueue(task);
        else
            TerminatedQueue.Enqueue(task);

        var core = (CoreViewModel)sender;
        var newTask = GetNextTask();

        core.CurrentTask = newTask;
    }

    private int GetFirstAvailableProcessId()
    {
        var firstAvailableId = ProcessIds.FirstOrDefault(x => !ProcessIds.Contains(x + 1));
        return firstAvailableId + 1;
    }

    private char GetChar(int offset) => (char)('a' + offset);

    private (int? burstTime, int? threadCount) GetTaskData(string burstTimeString, string threadCountString)
    {
        var burstTimeConversion = int.TryParse(burstTimeString, out var burstTime);
        if (!burstTimeConversion)
            return (null, null);

        var threadCountConversion = int.TryParse(threadCountString, out var threadCount);
        if (!threadCountConversion)
            return (null, null);

        return (burstTime, threadCount);
    }
}