using System;

namespace ZombieApp.Services
{
    /// <summary>
    /// Реєстрація сервісу в контейнері
    /// </summary>
    internal class ServiceRegistration
    {
        public Type ServiceType { get; }
        public Type ImplementationType { get; }
        public ServiceLifetime Lifetime { get; }
        public object Instance { get; set; }
        public Func<object> Factory { get; set; }

        public ServiceRegistration(Type serviceType, Type implementationType, ServiceLifetime lifetime)
        {
            ServiceType = serviceType;
            ImplementationType = implementationType;
            Lifetime = lifetime;
        }

        public ServiceRegistration(Type serviceType, object instance)
        {
            ServiceType = serviceType;
            ImplementationType = instance.GetType();
            Lifetime = ServiceLifetime.Singleton;
            Instance = instance;
        }

        public ServiceRegistration(Type serviceType, Func<object> factory, ServiceLifetime lifetime)
        {
            ServiceType = serviceType;
            ImplementationType = null;
            Lifetime = lifetime;
            Factory = factory;
        }
    }
}
