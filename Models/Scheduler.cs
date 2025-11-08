using System;
using System.Collections.Generic;
using System.Linq;

namespace SchedulerProject.Models;

public class Scheduler
{
    private readonly List<CPU> _cpus = [];

    private Queue<CPUTask> _newQueue = new();
    private Queue<CPUTask> _readyQueue = new();
    private Queue<CPUTask> _waitingQueue = new();

    private int _taskCount;

    private Modes _mode;
    
    public Scheduler(IEnumerable<CPU> cpus, IEnumerable<CPUTask> tasks, Modes mode = Modes.FIFO)
    {
        _cpus.AddRange(cpus);
        _mode = mode;

        foreach (var task in tasks)
            _newQueue.Enqueue(task);

        _taskCount = _newQueue.Count;

        ListenCPUEvents();
    }

    private void ListenCPUEvents()
    {
        foreach (var cpu in _cpus)
        {
            cpu.OnNewTaskRequested += CPURequestedTask;
            cpu.OnTaskFinished += CPUFinishedTask;
        }
    }

    private void CPURequestedTask(object? sender, TaskEventArgs e)
    {
        if (sender == null)
            throw new Exception("Null CPU is requesting a task");
        var cpu = (CPU) sender;

        var currentTask = e.CurrentTask;
        if (currentTask != null)
            _readyQueue.Enqueue(currentTask);

        var task = GetNextTask();

        if (task == null)
            return;
        
        Console.WriteLine($"\nAssigning task {task.Id} to CPU");

        cpu.CurrentTask = task;
    }
    
    private static void CPUFinishedTask(object? sender, TaskEventArgs e)
    {
        if (e.CurrentTask == null)
            return;
        Console.WriteLine($"Task Finished \n{e.CurrentTask}\n");
    }

    public void ExecuteCycle()
    {
        foreach(var cpu in _cpus)
            cpu.ExecuteTask();
    }

    private CPUTask? GetNextTask()
    {
        PrepareTasks();
        
        if (_mode == Modes.FIFO)
            return GetNextTaskFIFO();
        
        // Should never be reached !
        return new CPUTask(-1, -1, -1, false);
    }

    private void PrepareTasks()
    {
        while (_newQueue.Count > 0)
            _readyQueue.Enqueue(_newQueue.Dequeue());
    }

    private CPUTask? GetNextTaskFIFO()
    {
        return _readyQueue.Count <= 0 ? null : _readyQueue.Dequeue();
    }
    
    
}

public enum Modes
{
    FIFO,
}