using System.Threading.Tasks;

namespace ZombieApp.Services
{
    public interface IService
    {
        public bool Initialized { get; set; }

        public async Task Initialize()
        {
            var tsc = new TaskCompletionSource<bool>();
            tsc.SetResult(true);
            await tsc.Task;
        }

        public void Dispose();
    }
}
