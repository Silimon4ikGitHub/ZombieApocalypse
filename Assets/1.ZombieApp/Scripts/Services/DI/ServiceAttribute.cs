using System;

namespace ZombieApp.Services
{
    /// <summary>
    /// Атрибут для автоматичної реєстрації сервісів
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public class ServiceAttribute : Attribute
    {
        public ServiceLifetime Lifetime { get; }
        public Type ServiceType { get; }

        public ServiceAttribute(ServiceLifetime lifetime = ServiceLifetime.Singleton)
        {
            Lifetime = lifetime;
        }

        public ServiceAttribute(Type serviceType, ServiceLifetime lifetime = ServiceLifetime.Singleton)
        {
            ServiceType = serviceType;
            Lifetime = lifetime;
        }
    }
}
