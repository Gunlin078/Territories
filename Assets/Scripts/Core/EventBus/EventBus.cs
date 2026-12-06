using System.Collections.Generic;
using System;

public class EventBus : IEventBus
{
    private readonly Dictionary<Type, Delegate> _handlers = new();

    public void Subscribe<T>(Action<T> handler)
        => _handlers[typeof(T)] = Delegate.Combine(
               _handlers.TryGetValue(typeof(T), out var d) ? d : null, handler);

    public void Unsubscribe<T>(Action<T> handler)
        => _handlers[typeof(T)] = Delegate.Remove(
               _handlers.TryGetValue(typeof(T), out var d) ? d : null, handler);

    public void Publish<T>(T evt)
    {
        if (_handlers.TryGetValue(typeof(T), out var d))
            (d as Action<T>)?.Invoke(evt);
    }
}