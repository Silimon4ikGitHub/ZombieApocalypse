using ZombieApp.Services;
using UnityEngine;
using System.Threading.Tasks;

namespace ZombieApp.Services
{
    public class SaveLoadService: IService
    {
        public bool Initialized { get; set; }

        public async Task Initialize()
        {
            Debug.Log("[SaveLoadService] Initialized");

            var tsc = new TaskCompletionSource<bool>();
            tsc.SetResult(true);
            await tsc.Task;
        }

        public void Load()
        {
            Debug.Log("[SaveLoadService] Load");
        }

        public void Dispose()
        {
            
        }
    }
}
