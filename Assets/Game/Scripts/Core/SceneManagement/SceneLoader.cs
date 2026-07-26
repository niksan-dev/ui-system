using System.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Game.Core.SceneManagement
{
    public class SceneLoader
    {
        public async Task LoadSceneAsync(string sceneName)
        {
            // AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

            // while (!operation.isDone)
            //     await Task.Yield();
        }
    }
}