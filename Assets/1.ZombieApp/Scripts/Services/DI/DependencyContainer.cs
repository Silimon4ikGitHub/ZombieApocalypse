using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZombieApp.Services
{
    /// <summary>
    /// Контейнер для управління залежностями та їх життєвим циклом
    /// </summary>
    public class DependencyContainer
    {
        private readonly Dictionary<Type, ServiceRegistration> _registrations = new();
        private readonly Dictionary<Type, object> _singletons = new();
        private readonly Dictionary<Type, object> _scopedInstances = new();
        private bool _isDisposed = false;

        /// <summary>
        /// Реєструє сервіс з конкретним життєвим циклом
        /// </summary>
        public void Register<TService, TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Singleton)
            where TService : class
            where TImplementation : class, TService
        {
            Register(typeof(TService), typeof(TImplementation), lifetime);
        }

        /// <summary>
        /// Реєструє сервіс з фабрикою
        /// </summary>
        public void Register<TService>(Func<TService> factory, ServiceLifetime lifetime = ServiceLifetime.Singleton)
            where TService : class
        {
            var registration = new ServiceRegistration(
                typeof(TService),
                () => factory(),
                lifetime
            );
            
            _registrations[typeof(TService)] = registration;
        }

        /// <summary>
        /// Реєструє готовий екземпляр як singleton
        /// </summary>
        public void RegisterInstance<TService>(TService instance) where TService : class
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            var registration = new ServiceRegistration(typeof(TService), instance);
            _registrations[typeof(TService)] = registration;
            _singletons[typeof(TService)] = instance;
        }

        /// <summary>
        /// Реєструє готовий екземпляр як singleton за типом
        /// </summary>
        public void RegisterInstance(Type serviceType, object instance)
        {
            if (instance == null)
            {
                throw new ArgumentNullException(nameof(instance));
            }

            if (!serviceType.IsAssignableFrom(instance.GetType()))
            {
                throw new ArgumentException(
                    $"Instance type {instance.GetType().Name} is not assignable to {serviceType.Name}"
                );
            }

            var registration = new ServiceRegistration(serviceType, instance);
            _registrations[serviceType] = registration;
            _singletons[serviceType] = instance;
        }

        /// <summary>
        /// Реєструє сервіс (базова версія)
        /// </summary>
        private void Register(Type serviceType, Type implementationType, ServiceLifetime lifetime)
        {
            if (!serviceType.IsAssignableFrom(implementationType))
            {
                throw new ArgumentException(
                    $"Type {implementationType.Name} is not assignable to {serviceType.Name}"
                );
            }

            var registration = new ServiceRegistration(serviceType, implementationType, lifetime);
            _registrations[serviceType] = registration;
        }

        /// <summary>
        /// Отримує сервіс з контейнера
        /// </summary>
        public TService Resolve<TService>() where TService : class
        {
            return (TService)Resolve(typeof(TService));
        }

        /// <summary>
        /// Отримує сервіс з контейнера (базова версія)
        /// </summary>
        public object Resolve(Type serviceType)
        {
            if (_isDisposed)
            {
                throw new ObjectDisposedException(nameof(DependencyContainer));
            }

            if (!_registrations.TryGetValue(serviceType, out var registration))
            {
                Debug.LogError($"Service of type {serviceType.Name} is not registered");
                return null;
            }

            return CreateInstance(registration);
        }

        /// <summary>
        /// Створює екземпляр сервісу з урахуванням lifetime
        /// </summary>
        private object CreateInstance(ServiceRegistration registration)
        {
            switch (registration.Lifetime)
            {
                case ServiceLifetime.Singleton:
                    if (registration.Instance != null)
                    {
                        return registration.Instance;
                    }

                    if (_singletons.TryGetValue(registration.ServiceType, out var singleton))
                    {
                        return singleton;
                    }

                    var singletonInstance = CreateServiceInstance(registration);
                    _singletons[registration.ServiceType] = singletonInstance;
                    registration.Instance = singletonInstance;
                    return singletonInstance;

                case ServiceLifetime.Scoped:
                    if (_scopedInstances.TryGetValue(registration.ServiceType, out var scoped))
                    {
                        return scoped;
                    }

                    var scopedInstance = CreateServiceInstance(registration);
                    _scopedInstances[registration.ServiceType] = scopedInstance;
                    return scopedInstance;

                case ServiceLifetime.Transient:
                    return CreateServiceInstance(registration);

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Створює екземпляр сервісу з автоматичною ін'єкцією залежностей
        /// </summary>
        private object CreateServiceInstance(ServiceRegistration registration)
        {
            if (registration.Factory != null)
            {
                return registration.Factory();
            }

            if (registration.Instance != null)
            {
                return registration.Instance;
            }

            var implementationType = registration.ImplementationType;
            
            // Спробуємо знайти конструктор з найбільшою кількістю параметрів
            var constructors = implementationType.GetConstructors();
            if (constructors.Length == 0)
            {
                // Якщо немає конструкторів, використовуємо конструктор за замовчуванням
                return Activator.CreateInstance(implementationType);
            }

            // Сортуємо конструктори за кількістю параметрів (найбільше спочатку)
            Array.Sort(constructors, (a, b) => b.GetParameters().Length.CompareTo(a.GetParameters().Length));

            foreach (var constructor in constructors)
            {
                var parameters = constructor.GetParameters();
                var parameterInstances = new object[parameters.Length];

                bool canResolve = true;
                for (int i = 0; i < parameters.Length; i++)
                {
                    var paramType = parameters[i].ParameterType;
                    if (!_registrations.ContainsKey(paramType))
                    {
                        canResolve = false;
                        break;
                    }

                    parameterInstances[i] = Resolve(paramType);
                    if (parameterInstances[i] == null)
                    {
                        canResolve = false;
                        break;
                    }
                }

                if (canResolve)
                {
                    var instance = constructor.Invoke(parameterInstances);
                    InjectFields(instance);
                    return instance;
                }
            }

            // Якщо не вдалося знайти підходящий конструктор, використовуємо конструктор за замовчуванням
            return Activator.CreateInstance(implementationType);
        }

        /// <summary>
        /// Ін'єктує залежності в поля, позначені атрибутом [Inject]
        /// </summary>
        private void InjectFields(object instance)
        {
            var type = instance.GetType();
            var fields = type.GetFields(System.Reflection.BindingFlags.NonPublic | 
                                       System.Reflection.BindingFlags.Public | 
                                       System.Reflection.BindingFlags.Instance);

            foreach (var field in fields)
            {
                var injectAttribute = field.GetCustomAttributes(typeof(InjectAttribute), false);
                if (injectAttribute.Length > 0 && _registrations.ContainsKey(field.FieldType))
                {
                    var dependency = Resolve(field.FieldType);
                    if (dependency != null)
                    {
                        field.SetValue(instance, dependency);
                    }
                }
            }
        }

        /// <summary>
        /// Очищає scoped інстанси (викликається при завершенні області)
        /// </summary>
        public void ClearScoped()
        {
            _scopedInstances.Clear();
        }

        /// <summary>
        /// Перевіряє, чи зареєстрований сервіс
        /// </summary>
        public bool IsRegistered<TService>()
        {
            return _registrations.ContainsKey(typeof(TService));
        }

        /// <summary>
        /// Перевіряє, чи зареєстрований сервіс за типом
        /// </summary>
        public bool IsRegistered(Type serviceType)
        {
            return _registrations.ContainsKey(serviceType);
        }

        /// <summary>
        /// Очищає всі реєстрації та інстанси
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed) return;

            _singletons.Clear();
            _scopedInstances.Clear();
            _registrations.Clear();
            _isDisposed = true;
        }
    }
}
