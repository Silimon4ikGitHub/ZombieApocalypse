using UnityEngine;
using ZombieApp.Services;

namespace ZombieApp.Boots
{
    public class AppBoot : MonoBehaviour
    {
        [SerializeField] private DependencyController _DI_Controller;

        public void Start()
        {
            _DI_Controller.SetupDI();

            InitializeServices();
        }

        private void InitializeServices()
        {
            var saveLoadService = ServiceLocator.Get<SaveLoadService>();

            saveLoadService.Initialize();

            _DI_Controller.InitializeServices();
        }
    }
}
