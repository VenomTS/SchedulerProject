using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;

namespace SchedulerProject.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<TaskViewModel> NewQueueItems { get; set; } = 
    [
        new TaskViewModel { ProcessId = 1, BurstTime = 10, ElapsedTime = 3 },
    ];
    
    public ObservableCollection<TaskViewModel> ReadyQueueItems { get; set; } = 
    [
        new TaskViewModel { ProcessId = 1, BurstTime = 10, ElapsedTime = 3 },
    ];
    
    public ObservableCollection<TaskViewModel> WaitingQueueItems { get; set; } = 
    [
        new TaskViewModel { ProcessId = 1, BurstTime = 10, ElapsedTime = 3 },
    ];

    [RelayCommand]
    private void CreateTask()
    {
        NewQueueItems.Add(new TaskViewModel { ProcessId = 2, BurstTime = 50, ElapsedTime = 33 });
    }
}