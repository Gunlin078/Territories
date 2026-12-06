using System.Collections.Generic;
using System;

public static class Services
{
    private static readonly Dictionary<Type, object> _map = new();

    public static void Register<T>(T service) where T : class
        => _map[typeof(T)] = service;

    public static T Get<T>() where T : class
        => _map.TryGetValue(typeof(T), out var s) ? (T)s
            : throw new InvalidOperationException($"Service {typeof(T).Name} not registered");

    public static void Clear() => _map.Clear();
}