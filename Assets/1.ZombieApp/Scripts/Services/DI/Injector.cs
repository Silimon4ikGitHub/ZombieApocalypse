using System.Reflection;
using UnityEngine;

namespace ZombieApp.Services
{
    /// <summary>
    /// Допоміжний клас для ін'єкції залежностей в MonoBehaviour компоненти
    /// </summary>
    public static class Injector
    {
        /// <summary>
        /// Ін'єктує залежності в MonoBehaviour компонент
        /// </summary>
        public static void Inject(MonoBehaviour target)
        {
            if (target == null)
            {
                Debug.LogError("Target MonoBehaviour is null");
                return;
            }

            InjectFields(target);
            InjectProperties(target);
        }

        /// <summary>
        /// Ін'єктує залежності в поля
        /// </summary>
        private static void InjectFields(object target)
        {
            var type = target.GetType();
            var fields = type.GetFields(BindingFlags.NonPublic | 
                                       BindingFlags.Public | 
                                       BindingFlags.Instance);

            foreach (var field in fields)
            {
                var injectAttribute = field.GetCustomAttribute<InjectAttribute>();
                if (injectAttribute != null)
                {
                    var fieldType = field.FieldType;
                    if (ServiceLocator.IsRegistered(fieldType))
                    {
                        var dependency = ServiceLocator.Get(fieldType);
                        if (dependency != null)
                        {
                            field.SetValue(target, dependency);
                        }
                        else
                        {
                            Debug.LogWarning($"Failed to resolve dependency for field {field.Name} of type {fieldType.Name}");
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Service of type {fieldType.Name} is not registered for field {field.Name}");
                    }
                }
            }
        }

        /// <summary>
        /// Ін'єктує залежності в властивості
        /// </summary>
        private static void InjectProperties(object target)
        {
            var type = target.GetType();
            var properties = type.GetProperties(BindingFlags.NonPublic | 
                                               BindingFlags.Public | 
                                               BindingFlags.Instance);

            foreach (var property in properties)
            {
                var injectAttribute = property.GetCustomAttribute<InjectAttribute>();
                if (injectAttribute != null && property.CanWrite)
                {
                    var propertyType = property.PropertyType;
                    if (ServiceLocator.IsRegistered(propertyType))
                    {
                        var dependency = ServiceLocator.Get(propertyType);
                        if (dependency != null)
                        {
                            property.SetValue(target, dependency);
                        }
                        else
                        {
                            Debug.LogWarning($"Failed to resolve dependency for property {property.Name} of type {propertyType.Name}");
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"Service of type {propertyType.Name} is not registered for property {property.Name}");
                    }
                }
            }
        }
    }
}
