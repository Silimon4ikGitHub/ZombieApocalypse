using UnityEngine;

namespace ZombieApp.Services
{
    public static class ServiceLocator
    {
        private static DependencyContainer _container;
        public static void Initialize(DependencyContainer container)
        {
            if (container == null)
            {
                Debug.LogError("DependencyContainer cannot be null");
                return;
            }

            _container = container;
        }

        public static TService Get<TService>() where TService : class
        {
            if (_container == null)
            {
                Debug.LogError("ServiceLocator is not initialized. Call Initialize() first.");
                return null;
            }

            return _container.Resolve<TService>();
        }

        public static object Get(System.Type serviceType)
        {
            if (_container == null)
            {
                Debug.LogError("ServiceLocator is not initialized. Call Initialize() first.");
                return null;
            }

            return _container.Resolve(serviceType);
        }
        public static bool IsRegistered<TService>()
        {
            return _container != null && _container.IsRegistered<TService>();
        }

        public static bool IsRegistered(System.Type serviceType)
        {
            return _container != null && _container.IsRegistered(serviceType);
        }

        public static void ClearScoped()
        {
            _container?.ClearScoped();
        }

        public static void Dispose()
        {
            _container?.Dispose();
            _container = null;
        }
    }
}
