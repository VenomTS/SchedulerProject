using CommunityToolkit.Mvvm.ComponentModel;

namespace SchedulerProject.ViewModels;

public partial class TaskViewModel : ViewModelBase
{

    [ObservableProperty] private int _processId;
    [ObservableProperty] private int _burstTime;
    [ObservableProperty] private int _elapsedTime;

}