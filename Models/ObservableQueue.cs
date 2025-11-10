using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace SchedulerProject.Models;

public class ObservableQueue<T> : Collection<T>, INotifyCollectionChanged
{
    private readonly List<T> _queue = [];

    public void Enqueue(T element)
    {
        _queue.Add(element);
        CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, element, _queue.Count - 1));
    }

    public T? Dequeue()
    {
        if (_queue.Count <= 0)
            return default;

        var element = _queue[0];
        _queue.RemoveAt(0);
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, element, 0));

        return element;
    }

    public void RemoveElementAt(int index)
    {
        if (_queue.Count <= 0 || index >= _queue.Count)
            return;

        var element = _queue[index];
        _queue.RemoveAt(index);
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, element, index));
    }

    public T? PeekFront() => _queue.Count <= 0 ? default : _queue[0];

    public bool IsEmpty() => _queue.Count <= 0;
    public event NotifyCollectionChangedEventHandler? CollectionChanged;

    public List<T> GetQueueData() => _queue;
}