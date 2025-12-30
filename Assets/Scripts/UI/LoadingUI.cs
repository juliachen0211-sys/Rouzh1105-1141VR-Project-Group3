using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    public Slider progressBar;
    public TextMeshProUGUI progressText;

    private string targetSceneName;

    void Start()
    {
        // 從靜態變數取得要載入的目標場景
        targetSceneName = SceneLoadManager.Instance.targetScene;
        if (string.IsNullOrEmpty(targetSceneName))
        {
            Debug.LogError("No target scene specified!");
            return;
        }

        StartCoroutine(LoadSceneAsync());
    }

    System.Collections.IEnumerator LoadSceneAsync()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(targetSceneName);
        operation.allowSceneActivation = false;
        operation.priority = 1; // 設置高優先級
        
        while (operation.progress < 0.9f)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // 更新 UI
            if (progressBar != null)
                progressBar.value = progress;
            if (progressText != null)
                progressText.text = string.Format("Loading... {0}%", Mathf.RoundToInt(progress * 100));

            yield return null;
        }

        progressBar.value = 1.0f;
        yield return new WaitForSeconds(0.5f);
        
        System.GC.Collect();
        yield return null;

        if (progressText != null)
            progressText.text = "載入完成！";
        
        operation.allowSceneActivation = true;
        System.GC.Collect();
        // 等待場景完全激活
        while (!operation.isDone)
        {
            yield return null;
        }

        yield return null;

    }
}