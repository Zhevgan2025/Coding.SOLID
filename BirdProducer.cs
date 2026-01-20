using System;
using System.Collections.Generic;

namespace Coding.SOLID
{
    public interface IBirdProducer
    {
        T Produce<T>() where T : class;
    }

    public class BirdProducer : IBirdProducer
    {
        private readonly Dictionary<Type, Func<object>> _factories;

        public BirdProducer(Dictionary<Type, Func<object>> factories)
        {
            _factories = factories;
        }

        public T Produce<T>() where T : class
        {
            if (_factories.TryGetValue(typeof(T), out var factory))
                return (T)factory();

            throw new InvalidOperationException($"Factory for {typeof(T).Name} is not registered.");
        }
    }
}

