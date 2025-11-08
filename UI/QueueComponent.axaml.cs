using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SchedulerProject.ViewModels;

namespace SchedulerProject.UI;

public partial class QueueComponent : UserControl
{
    public QueueComponent()
    {
        InitializeComponent();
    }

    public static readonly StyledProperty<string> QueueNameProperty = AvaloniaProperty.Register<QueueComponent, string>(
        nameof(QueueName));

    public string QueueName
    {
        get => GetValue(QueueNameProperty);
        set => SetValue(QueueNameProperty, value);
    }

    public static readonly StyledProperty<ObservableCollection<TaskViewModel>> QueueItemsProperty = AvaloniaProperty.Register<QueueComponent, ObservableCollection<TaskViewModel>>(
        nameof(QueueItems));

    public ObservableCollection<TaskViewModel> QueueItems
    {
        get => GetValue(QueueItemsProperty);
        set => SetValue(QueueItemsProperty, value);
    }
}