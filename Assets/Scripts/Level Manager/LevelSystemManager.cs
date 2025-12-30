using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSystemManager : SingletonMonoDontDestroy<LevelSystemManager>
{
    public List<LevelSystemData> LevelSystenData;

    public string LevelDataKey = "LevelSystenData";

    public int CurrentLevel = 0;

    private void Start()
    {
        LoadDataFronMemory();
    }


    public void LoadDataFronMemory()
    {
        if (PlayerPrefs.HasKey(LevelDataKey))
        {
            string json = PlayerPrefs.GetString(LevelDataKey);

            List<LevelSystemData> Data = JsonHelper.FromJson<LevelSystemData>(json).ToList();

            if (Data == null || Data.Count == 0)
            {
                Debug.Log("Data is == null or count == 0");
                return;
            }

            LevelSystenData = Data;
        }
        else
        {
            SaveToMemory();
        }
    }

    public void SaveToMemory()
    {
        if (LevelSystenData == null || LevelSystenData.Count == 0)
            return;

        string json = JsonHelper.ToJson(LevelSystenData.ToArray());

        PlayerPrefs.SetString(LevelDataKey, json);
    }


    public void UpdateData(int level, int rating)
    {
        if (rating > 0)
        {
            LevelSystenData[level].LevelLocked = false;
            if (rating > LevelSystenData[level].LevelRating)
            {
                LevelSystenData[level].LevelRating = rating;
            }

            int newlevel = (CurrentLevel + 1);

            if (newlevel < LevelSystenData.Count)
            {
                LevelSystenData[newlevel].LevelLocked = false;
            }

            SaveToMemory();
        }
    }

    public void CompletedLevel(int level, int rating)
    {
        UpdateData(level, rating);
    }

    public void LoadNewLevel()
    {
        int newlevel = (CurrentLevel + 1);
        if (LevelSystenData[newlevel].LevelScene != null)
        {
            string scene = LevelSystenData[newlevel].LevelScene;
            if (SceneUtility.GetBuildIndexByScenePath(scene) == 0)
            {
                Debug.LogError("Could not find scene name '" + scene + "'");
                return;
            }
            else
            {
                CurrentLevel = newlevel;
                SceneLoadManager.Instance.LoadScene(scene);
            }
        }
        else
        {
            Debug.LogError("Scene is not assigned to the Level");
            return;
        }
    }

    /// <summary>
    /// 查询获得三颗星的关卡数量
    /// </summary>
    /// <returns>获得三颗星的关卡数量</returns>
    public int GetThreeStarLevelCount()
    {
        if (LevelSystenData == null || LevelSystenData.Count == 0)
            return 0;

        int count = 0;
        foreach (var level in LevelSystenData)
        {
            if (level.LevelRating >= 3)
                count++;
        }

        return count;
    }
}