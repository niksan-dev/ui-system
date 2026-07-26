using System;
using System.Collections.Generic;

namespace Game.Core.Events
{
    public class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _listeners = new();

        public void Subscribe<T>(Action<T> listener)
        {
            var type = typeof(T);

            if (!_listeners.ContainsKey(type))
                _listeners[type] = new List<Delegate>();

            _listeners[type].Add(listener);
        }

        public void Unsubscribe<T>(Action<T> listener)
        {
            var type = typeof(T);

            if (!_listeners.ContainsKey(type))
                return;

            _listeners[type].Remove(listener);
        }

        public void Publish<T>(T evt)
        {
            var type = typeof(T);

            if (!_listeners.ContainsKey(type))
                return;

            foreach (var listener in _listeners[type])
                ((Action<T>)listener)?.Invoke(evt);
        }
    }
}