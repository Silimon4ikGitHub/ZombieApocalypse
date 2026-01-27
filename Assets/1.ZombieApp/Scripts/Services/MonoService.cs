using UnityEngine;

namespace ZombieApp.Services
{
    /// <summary>
    /// Базовий клас для MonoBehaviour сервісів
    /// </summary>
    public abstract class MonoService : MonoBehaviour, IService
    {
        protected virtual void Awake()
        {
            Initialize();
        }

        protected virtual void OnDestroy()
        {
            Dispose();
        }

        public virtual void Initialize()
        {
            // Перевизначити в похідних класах
        }

        public virtual void Dispose()
        {
            // Перевизначити в похідних класах
        }
    }
}
