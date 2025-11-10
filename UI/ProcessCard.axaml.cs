using Avalonia;
using Avalonia.Controls;

namespace SchedulerProject.UI;

public partial class ProcessCard : UserControl
{
    public ProcessCard()
    {
        InitializeComponent();
    }

    public static readonly StyledProperty<string> ProcessIDProperty = AvaloniaProperty.Register<ProcessCard, string>(
        nameof(ProcessID));

    public string ProcessID
    {
        get => GetValue(ProcessIDProperty);
        set => SetValue(ProcessIDProperty, value);
    }

    public static readonly StyledProperty<int> TaskPriorityProperty = AvaloniaProperty.Register<ProcessCard, int>(
        nameof(TaskPriority));

    public int TaskPriority
    {
        get => GetValue(TaskPriorityProperty);
        set => SetValue(TaskPriorityProperty, value);
    }

    public static readonly StyledProperty<int> BurstTimeProperty = AvaloniaProperty.Register<ProcessCard, int>(
        nameof(BurstTime));

    public int BurstTime
    {
        get => GetValue(BurstTimeProperty);
        set => SetValue(BurstTimeProperty, value);
    }

    public static readonly StyledProperty<int> ElapsedTimeProperty = AvaloniaProperty.Register<ProcessCard, int>(
        nameof(ElapsedTime));

    public int ElapsedTime
    {
        get => GetValue(ElapsedTimeProperty);
        set => SetValue(ElapsedTimeProperty, value);
    }
}