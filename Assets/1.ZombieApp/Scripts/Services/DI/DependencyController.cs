using NUnit.Framework;
using System;
using System.Threading.Tasks;
using UnityEngine;
using ZombieApp.Services;

public class DependencyController : MonoBehaviour
{
    [Header("Service Configuration")]
    [SerializeField] private bool autoRegisterMonoServices = true;

    [Header("ProjectServiceProvider")]

    protected ProjectServiceProvider _serviceProvider;

    public async Task SetupDI()
    {
        _serviceProvider = new ProjectServiceProvider();
        _serviceProvider.Initialize();

        RegisterServices();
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

    protected virtual void RegisterServices()
    {
        _serviceProvider.Register(new SaveLoadService());
    }
}
