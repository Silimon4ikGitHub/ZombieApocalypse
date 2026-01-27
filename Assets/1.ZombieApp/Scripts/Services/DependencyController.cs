using UnityEngine;
using ZombieApp.Services;

public class DependencyController : MonoBehaviour
{
    [Header("Service Configuration")]
    [SerializeField] private bool autoRegisterMonoServices = true;

    protected DependencyContainer _container;

    public void SetupDI()
    {
        InitializeContainer();
        RegisterServices();
        ServiceLocator.Initialize(_container);
        InjectDependencies();
    }

    private void InjectDependencies()
    {
        var allMonoBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (var mb in allMonoBehaviours)
        {
            Injector.Inject(mb);
        }
    }

    private void OnDestroy()
    {
        ServiceLocator.Dispose();
        _container?.Dispose();
    }
    private void InitializeContainer()
    {
        _container = new DependencyContainer();
    }

    public void InitializeServices()
    {
        var allMonoBehaviours = FindObjectsByType<MonoService>(FindObjectsSortMode.None);
        foreach (var service in allMonoBehaviours)
        {
            if (service is IService iService)
            {
                iService.Initialize();
            }
        }
    }

    protected virtual void RegisterServices()
    {
        _container.Register<SaveLoadService>(() => { var s = new SaveLoadService(); return s; }, ServiceLifetime.Singleton);

        if (autoRegisterMonoServices)
        {
            RegisterMonoServices();
        }
    }

    private void RegisterMonoServices()
    {
        var monoServices = FindObjectsByType<MonoService>(FindObjectsSortMode.None);
        foreach (var service in monoServices)
        {
            var serviceType = service.GetType();
            var interfaces = serviceType.GetInterfaces();

            bool registered = false;
            foreach (var interfaceType in interfaces)
            {
                if (interfaceType != typeof(IService))
                {
                    _container.RegisterInstance(interfaceType, service);
                    registered = true;
                }
            }

            if (!registered)
            {
                _container.RegisterInstance(serviceType, service);
            }
        }
    }
}
