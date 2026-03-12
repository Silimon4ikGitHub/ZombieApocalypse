using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using ZombieApp.Services;

public class ProjectServiceProvider
{
    public static ProjectServiceProvider Instance { get; private set; }

    private List<IService> ProjectServices = new();

    public void Initialize()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public async Task InitializeServices()
    {
        foreach (var service in ProjectServices)
        {
            await service.Initialize();
        }
    }

    public void Register(IService service)
    {
        ProjectServices.Add(service);
    }

    public T Get<T>() where T : class
    {
        foreach(var service in ProjectServices)
        {
            if (service is T target)
            {
                return target;
            }
        }

        Debug.Log("[ProjectServiceProvider] NO FOUND SERVICE");

        return null;
    }

    public bool IsAllServicesInitialized()
    {
        foreach (var service in ProjectServices)
        {
            if (service.Initialized == false)
            {
                return false;
            }
        }

        return true;
    }
}
