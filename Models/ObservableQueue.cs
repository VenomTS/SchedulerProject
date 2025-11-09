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
    private readonly Queue<T> _queue = [];

    public void Enqueue(T element)
    {
        _queue.Enqueue(element);
        CollectionChanged?.Invoke(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, element, _queue.Count - 1));
    }

    public T? Dequeue()
    {
        if (_queue.Count <= 0)
            return default;

        var element = _queue.Dequeue();
        CollectionChanged?.Invoke(this,
            new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, element, 0));

        return element;
    }

    public T? PeekFront() => _queue.Count <= 0 ? default : _queue.Peek();

    public bool IsEmpty() => _queue.Count <= 0;
    public event NotifyCollectionChangedEventHandler? CollectionChanged;
}