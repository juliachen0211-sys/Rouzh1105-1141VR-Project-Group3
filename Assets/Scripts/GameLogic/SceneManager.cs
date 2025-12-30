
using UnityEngine.SceneManagement;

public class SceneLoadManager : SingletonMonoDontDestroy<SceneLoadManager>
{
    public string targetScene = "";

    public void LoadScene(string sceneName)
    {
        targetScene = sceneName;
       SceneManager.LoadScene("LoadingScene"); // 先跳轉到 Loading 場景
    }
}