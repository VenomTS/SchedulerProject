using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SchedulerProject.ViewModels;

namespace SchedulerProject.UI;

public partial class CPUComponent : UserControl
{
    public CPUComponent()
    {
        InitializeComponent();
    }

    public static readonly StyledProperty<string> CoreIDProperty = AvaloniaProperty.Register<CPUComponent, string>(
        nameof(CoreID));

    public string CoreID
    {
        get => GetValue(CoreIDProperty);
        set => SetValue(CoreIDProperty, value);
    }

    public static readonly StyledProperty<TaskViewModel> CoreTaskProperty = AvaloniaProperty.Register<CPUComponent, TaskViewModel>(
        nameof(CoreTask));

    public TaskViewModel CoreTask
    {
        get => GetValue(CoreTaskProperty);
        set => SetValue(CoreTaskProperty, value);
    }
}