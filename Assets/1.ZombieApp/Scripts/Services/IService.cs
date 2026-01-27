namespace ZombieApp.Services
{
    /// <summary>
    /// Базовий інтерфейс для всіх сервісів
    /// </summary>
    public interface IService
    {
        /// <summary>
        /// Викликається при ініціалізації сервісу
        /// </summary>
        void Initialize();
        
        /// <summary>
        /// Викликається при очищенні сервісу
        /// </summary>
        void Dispose();
    }
}
