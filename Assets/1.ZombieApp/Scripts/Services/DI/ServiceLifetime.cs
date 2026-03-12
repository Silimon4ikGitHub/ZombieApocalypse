namespace ZombieApp.Services
{
    /// <summary>
    /// Визначає життєвий цикл сервісу в контейнері DI
    /// </summary>
    public enum ServiceLifetime
    {
        /// <summary>
        /// Один екземпляр на весь час життя додатку
        /// </summary>
        Singleton,
        
        /// <summary>
        /// Новий екземпляр при кожному запиті
        /// </summary>
        Transient,
        
        /// <summary>
        /// Один екземпляр в межах певної області (наприклад, сцени)
        /// </summary>
        Scoped
    }
}
