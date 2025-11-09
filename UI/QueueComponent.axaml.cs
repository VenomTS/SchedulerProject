using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using SchedulerProject.Models;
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

    public static readonly StyledProperty<ObservableQueue<TaskViewModel>> QueueItemsProperty = AvaloniaProperty.Register<QueueComponent, ObservableQueue<TaskViewModel>>(
        nameof(QueueItems));

    public ObservableQueue<TaskViewModel> QueueItems
    {
        get => GetValue(QueueItemsProperty);
        set => SetValue(QueueItemsProperty, value);
    }
}