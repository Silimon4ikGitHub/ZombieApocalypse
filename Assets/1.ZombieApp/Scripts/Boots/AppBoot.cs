using System.Threading.Tasks;
using UnityEngine;
using ZombieApp.Services;

namespace ZombieApp.Boots
{
    public class AppBoot : MonoBehaviour
    {
        [SerializeField] private DependencyController _DI_Controller;

        public void Start()
        {

            StartApp();


        }

        private async void StartApp()
        {
            await _DI_Controller.SetupDI();

            await InitializeServices();
        }

        private async Task InitializeServices()
        {
            await ProjectServiceProvider.Instance.InitializeServices();
            
            if (ProjectServiceProvider.Instance.IsAllServicesInitialized())
            {
                Debug.Log("[AppBoot] All services initialized successfully");
            }

            var saveLoadService = ProjectServiceProvider.Instance.Get<SaveLoadService>();

            saveLoadService.Load();
        }
    }
}
