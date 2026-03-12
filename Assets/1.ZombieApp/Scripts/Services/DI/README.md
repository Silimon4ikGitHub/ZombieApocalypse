# ZombieApp Dependency Injection System

Ідеальна система Dependency Injection для Unity проекту без зовнішніх залежностей.

## Особливості

✅ **Підтримка інтерфейсів** - реєстрація та резолв через інтерфейси  
✅ **Lifetime менеджмент** - Singleton, Transient, Scoped  
✅ **Автоматична ін'єкція** - через конструктор та атрибути  
✅ **MonoBehaviour підтримка** - автоматична реєстрація та ін'єкція  
✅ **Легкий та швидкий** - без зовнішніх залежностей  
✅ **Type-safe** - повна підтримка типів C#

## Швидкий старт

### 1. Налаштування Bootstrap

Додайте компонент `AppBoot` на GameObject у сцені (найкраще на окремий GameObject "Bootstrap"):

```csharp
using ZombieApp.Services;
using ZombieApp.Boots;

public class MyAppBoot : AppBoot
{
    protected override void RegisterServices()
    {
        base.RegisterServices(); // Важливо!
        
        // Реєстрація сервісів
        _container.Register<IInputService, InputService>(ServiceLifetime.Singleton);
        _container.Register<IPlayerService, PlayerService>(ServiceLifetime.Singleton);
    }
}
```

### 2. Створення сервісів

#### Звичайний сервіс з інтерфейсом:

```csharp
public interface IInputService
{
    Vector2 GetMovementInput();
}

public class InputService : IInputService
{
    public Vector2 GetMovementInput()
    {
        return new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
    }
}
```

#### Сервіс з залежностями (через конструктор):

```csharp
public interface IPlayerService
{
    void Move(Vector2 direction);
}

public class PlayerService : IPlayerService
{
    private readonly IInputService _inputService;

    // Автоматична ін'єкція через конструктор
    public PlayerService(IInputService inputService)
    {
        _inputService = inputService;
    }

    public void Move(Vector2 direction)
    {
        var input = _inputService.GetMovementInput();
        // Логіка руху
    }
}
```

#### MonoBehaviour сервіс:

```csharp
public interface IAudioService
{
    void PlaySound(string soundName);
}

public class AudioService : MonoService, IAudioService
{
    [SerializeField] private AudioSource audioSource;

    public override void Initialize()
    {
        base.Initialize();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    public void PlaySound(string soundName)
    {
        // Логіка відтворення звуку
    }
}
```

### 3. Використання ServiceLocator

```csharp
public class SomeClass
{
    public void DoSomething()
    {
        var inputService = ServiceLocator.Get<IInputService>();
        var movement = inputService.GetMovementInput();
    }
}
```

### 4. Ін'єкція через атрибути

```csharp
public class GameController : MonoBehaviour
{
    [Inject] private IInputService _inputService;
    [Inject] private IPlayerService _playerService;
    [Inject] private IAudioService _audioService;

    private void Start()
    {
        // Залежності автоматично ін'єктуються після ініціалізації AppBoot
    }
}
```

## Lifetime типи

### Singleton
Один екземпляр на весь час життя додатку:

```csharp
_container.Register<IInputService, InputService>(ServiceLifetime.Singleton);
```

### Transient
Новий екземпляр при кожному запиті:

```csharp
_container.Register<IBullet, Bullet>(ServiceLifetime.Transient);
```

### Scoped
Один екземпляр в межах певної області (наприклад, сцени):

```csharp
_container.Register<IGameSession, GameSession>(ServiceLifetime.Scoped);
```

Очищення scoped інстансів:
```csharp
ServiceLocator.ClearScoped();
```

## Реєстрація через фабрику

```csharp
_container.Register<IPlayerService>(() => new PlayerService(
    ServiceLocator.Get<IInputService>()
), ServiceLifetime.Singleton);
```

## Реєстрація готового екземпляру

```csharp
var myService = new MyService();
_container.RegisterInstance<IMyService>(myService);
```

## Автоматична реєстрація MonoService

Якщо `autoRegisterMonoServices = true` в `AppBoot`, всі компоненти, що наслідуються від `MonoService`, автоматично реєструються при старті сцени.

## Структура файлів

```
Services/
├── ServiceLifetime.cs          - Enum для типів життєвого циклу
├── ServiceRegistration.cs     - Внутрішній клас реєстрації
├── DependencyContainer.cs     - Основний контейнер DI
├── ServiceLocator.cs          - Глобальний Service Locator
├── InjectAttribute.cs         - Атрибут для ін'єкції
├── ServiceAttribute.cs        - Атрибут для автоматичної реєстрації
├── IService.cs                - Базовий інтерфейс сервісу
├── MonoService.cs             - Базовий клас для MonoBehaviour сервісів
├── Injector.cs                - Допоміжний клас для ін'єкції
└── Examples/
    └── ExampleServices.cs     - Приклади використання
```

## Переваги над Zenject

- ✅ Немає зовнішніх залежностей
- ✅ Легший та швидший
- ✅ Простіший у використанні
- ✅ Повна підтримка Unity MonoBehaviour
- ✅ Гнучка система lifetime
- ✅ Автоматична ін'єкція через конструктор та атрибути

## Best Practices

1. **Завжди використовуйте інтерфейси** для реєстрації сервісів
2. **Singleton для стабільних сервісів** (Input, Audio, Config)
3. **Transient для короткоживучих об'єктів** (Bullets, Effects)
4. **Scoped для об'єктів рівня сцени** (GameSession, LevelManager)
5. **Ін'єкція через конструктор** для звичайних класів
6. **Ін'єкція через [Inject]** для MonoBehaviour компонентів
7. **Реєструйте всі сервіси в AppBoot** для централізованого управління

## Приклад повної конфігурації

```csharp
public class GameAppBoot : AppBoot
{
    protected override void RegisterServices()
    {
        base.RegisterServices();
        
        // Core services
        _container.Register<IInputService, InputService>(ServiceLifetime.Singleton);
        _container.Register<IAudioService, AudioService>(ServiceLifetime.Singleton);
        _container.Register<ISaveService, SaveService>(ServiceLifetime.Singleton);
        
        // Game services
        _container.Register<IPlayerService, PlayerService>(ServiceLifetime.Singleton);
        _container.Register<IEnemyService, EnemyService>(ServiceLifetime.Singleton);
        
        // Transient для об'єктів, що створюються часто
        _container.Register<IBullet, Bullet>(ServiceLifetime.Transient);
        
        // Scoped для об'єктів рівня сцени
        _container.Register<IGameSession, GameSession>(ServiceLifetime.Scoped);
    }
}
```
