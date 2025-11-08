using Avalonia;
using Avalonia.Controls;

namespace SchedulerProject.UI;

public partial class ProcessCard : UserControl
{
    public ProcessCard()
    {
        InitializeComponent();
    }

    public static readonly StyledProperty<int> ProcessIDProperty = AvaloniaProperty.Register<ProcessCard, int>(
        nameof(ProcessID));

    public int ProcessID
    {
        get => GetValue(ProcessIDProperty);
        set => SetValue(ProcessIDProperty, value);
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