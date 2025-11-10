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
    [ObservableProperty] private int _taskPriority = 1;
    
    private SchedulingMethods _schedulingMethod = SchedulingMethods.FIFO;
    private bool _useAging;
    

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
    
    private TaskViewModel? GetNextTask()
    {
        return _schedulingMethod switch
        {
            SchedulingMethods.FIFOP => GetNextTaskFIFOP(),
            SchedulingMethods.LTF => GetNextTaskLTF(),
            SchedulingMethods.LTFP => GetNextTaskLTFP(),
            _ => GetNextTaskFIFO()
        };
    }

    private TaskViewModel? GetNextTaskFIFO() => ReadyQueue.Dequeue();

    private TaskViewModel? GetNextTaskFIFOP()
    {
        var queueData = ReadyQueue.GetQueueData();

        var highestPriorityTask =
            queueData.FirstOrDefault(x => x.TaskPriority == queueData.Max(selector => selector.TaskPriority));

        if (highestPriorityTask == null)
            return null;

        var index = queueData.IndexOf(highestPriorityTask);

        ReadyQueue.RemoveElementAt(index);

        return highestPriorityTask;
    }

    private TaskViewModel? GetNextTaskLTF()
    {
        var queueData = ReadyQueue.GetQueueData();

        var index = -1;
        var leastTime = int.MaxValue;

        for (int i = 0; i < queueData.Count; i++)
        {
            var burstTime = queueData[i].BurstTime;
            var elapsedTime = queueData[i].ElapsedTime;
            var timeLeft = burstTime - elapsedTime;
            if (timeLeft <= 0)
                continue;

            if (timeLeft >= leastTime)
                continue;

            leastTime = timeLeft;
            index = i;
        }

        if (index == -1)
            return null;

        var element = queueData[index];

        ReadyQueue.RemoveElementAt(index);
        return element;
    }

    private TaskViewModel? GetNextTaskLTFP()
    {
        var queueData = ReadyQueue.GetQueueData();

        var highestPriorityTasks =
            queueData.FindAll(x => x.TaskPriority == queueData.Max(selector => selector.TaskPriority));

        var index = -1;
        var leastTime = int.MaxValue;

        for (int i = 0; i < queueData.Count; i++)
        {
            var burstTime = queueData[i].BurstTime;
            var elapsedTime = queueData[i].ElapsedTime;
            var timeLeft = burstTime - elapsedTime;
            if (timeLeft <= 0)
                continue;

            if (timeLeft >= leastTime)
                continue;

            leastTime = timeLeft;
            index = i;
        }
        
        if (index == -1)
            return null;

        var element = queueData[index];

        ReadyQueue.RemoveElementAt(index);
        return element;
    }

    [RelayCommand]
    private void SimulateCycle()
    {
        ExecuteAging();
        ExecuteTasks();
        NewToReady();
        AssignTasksToCores();
        ProceedWaiting();
    }

    [RelayCommand]
    private void ToggleAging() => _useAging = !_useAging;

    [RelayCommand]
    private void ChangeSchedulingMethod(object data)
    {
        _schedulingMethod = data switch
        {
            "FIFOP" => SchedulingMethods.FIFOP,
            "LTF" => SchedulingMethods.LTF,
            "LTFP" => SchedulingMethods.LTFP,
            _ => SchedulingMethods.FIFO,
        };
    }

    private void ExecuteAging()
    {
        if (!_useAging)
            return;
        
        var queueData = ReadyQueue.GetQueueData();
        foreach (var task in queueData)
            task.TaskPriority += 1;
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
                TaskPriority = TaskPriority,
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
                    TaskPriority = TaskPriority,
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
        TaskPriority = 1;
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

public enum SchedulingMethods
{
    FIFO, // First In - First Out
    FIFOP, // First In - First Out + Priority
    LTF, // Least Time First
    LTFP, // Least Time First + Priority
}