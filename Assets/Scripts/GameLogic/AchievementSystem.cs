using UnityEngine;
using System.Collections.Generic;

public class AchievementSystem : SingletonMonoDontDestroy<AchievementSystem>
{
    // 成就類型枚舉
    public enum AchievementType
    {
        DistanceBeginner, // 跑酷新手 - 距離超過800米
        CoinHunter, // 金幣獵人 - 收集100金幣
        EnduranceMaster, // 耐力達人 - 距離超過3000米
        LevelMaster // 闖關達人 - 有3個三顆星以上的關卡
    }

    // 成就數據結構
    [System.Serializable]
    public class AchievementData
    {
        public AchievementType type;
        public string name;
        public string description;
        public bool unlocked;
        public int rewardCoins;
        public bool rewardClaimed;
        public int commonParam;
    }

    // 所有成就列表
    public List<AchievementData> achievements = new List<AchievementData>();

    protected override void Awake()
    {
        InitializeAchievements();
        LoadAchievements();
    }
    

    // 初始化成就
    void InitializeAchievements()
    {
        if (achievements.Count == 0)
        {
            achievements.Add(new AchievementData
            {
                type = AchievementType.DistanceBeginner,
                name = "跑酷新手",
                description = "距離超過800米",
                unlocked = false,
                rewardCoins = 10,
                rewardClaimed = false,
                commonParam = 800
            });

            achievements.Add(new AchievementData
            {
                type = AchievementType.CoinHunter,
                name = "金幣獵人",
                description = "收集100金幣",
                unlocked = false,
                rewardCoins = 100,
                rewardClaimed = false,
                commonParam = 100
            });

            achievements.Add(new AchievementData
            {
                type = AchievementType.EnduranceMaster,
                name = "耐力達人",
                description = "逃脫距離超過3000米",
                unlocked = false,
                rewardCoins = 200,
                rewardClaimed = false,
                commonParam = 3000
            });

            achievements.Add(new AchievementData
            {
                type = AchievementType.LevelMaster,
                name = "闖關達人",
                description = "有3個三顆星以上的關卡",
                unlocked = false,
                rewardCoins = 500,
                rewardClaimed = false,
                commonParam = 3
            });
            Debug.Log("[AchievementSystem] 成功初始化 " + achievements.Count + " 個成就");
        }
    }

    // 更新距離成就
    public void UpdateDistanceAchievements(float distance)
    {
        // 跑酷新手：距離超過800米
        if (distance >= 800f && !IsUnlocked(AchievementType.DistanceBeginner))
        {
            Debug.Log("[AchievementSystem] 觸發跑酷新手成就，當前距離: " + distance);
            UnlockAchievement(AchievementType.DistanceBeginner);
        }

        // 耐力達人：距離超過3000米
        if (distance >= 3000f && !IsUnlocked(AchievementType.EnduranceMaster))
        {
            Debug.Log("[AchievementSystem] 觸發耐力達人成就，當前距離: " + distance);
            UnlockAchievement(AchievementType.EnduranceMaster);
        }
    }

    // 更新金幣成就
    public void UpdateCoinAchievements()
    {
        // 金幣獵人：收集100金幣
        float totalCoins = GameData.LoadCoin();
        if (totalCoins >= 100f && !IsUnlocked(AchievementType.CoinHunter))
        {
            Debug.Log("[AchievementSystem] 觸發金幣獵人成就，當前金幣數: " + totalCoins);
            UnlockAchievement(AchievementType.CoinHunter);
        }
    }

    // 更新關卡成就
    public void UpdateLevelAchievements()
    {
        // 闖關達人：有3個三顆星以上的關卡
        if (LevelSystemManager.Instance != null)
        {
            int threeStarLevels = 0;
            foreach (var level in LevelSystemManager.Instance.LevelSystenData)
            {
                if (level.LevelRating >= 3)
                {
                    threeStarLevels++;
                }
            }

            Debug.Log("[AchievementSystem] 檢測到 " + threeStarLevels + " 個三星關卡");

            if (threeStarLevels >= 3 && !IsUnlocked(AchievementType.LevelMaster))
            {
                Debug.Log("[AchievementSystem] 觸發闖關達人成就");
                UnlockAchievement(AchievementType.LevelMaster);
            }
        }
    }

    // 解鎖成就
    void UnlockAchievement(AchievementType type)
    {
        AchievementData achievement = GetAchievement(type);
        if (achievement != null && !achievement.unlocked)
        {
            achievement.unlocked = true;
            Debug.Log("[AchievementSystem] 解鎖成就: " + achievement.name);
            ShowAchievementNotification(achievement);
            SaveAchievements();
        }
    }

    // 顯示成就通知
    void ShowAchievementNotification(AchievementData achievement)
    {

            string text = "成就解鎖: " + achievement.name;
            EventSystem.Trigger(EventNames.ShowFloatingText,new FloatingTextData(text, 0, Color.green));
  
    }

    // 檢查成就是否已解鎖
    public bool IsUnlocked(AchievementType type)
    {
        AchievementData achievement = GetAchievement(type);
        bool unlocked = achievement != null && achievement.unlocked;
        if (achievement == null)
        {
            Debug.LogError("[AchievementSystem] 檢查不存在的成就是否解鎖: " + type);
        }

        return unlocked;
    }

    // 獲取成就數據
    AchievementData GetAchievement(AchievementType type)
    {
        foreach (AchievementData achievement in achievements)
        {
            if (achievement.type == type)
                return achievement;
        }

        return null;
    }

    // 領取獎勵
    public bool ClaimReward(AchievementType type)
    {
        AchievementData achievement = GetAchievement(type);
        if (achievement != null && achievement.unlocked && !achievement.rewardClaimed)
        {
            achievement.rewardClaimed = true;
            Debug.Log("[AchievementSystem] 領取成就獎勵: " + achievement.name + ", 獎勵金幣: " + achievement.rewardCoins);

            // 添加金幣獎勵
            int currentCoins = GameData.LoadCoin();
            GameData.SaveCoin(currentCoins + achievement.rewardCoins);
            Debug.Log("[AchievementSystem] 更新金幣數量，之前: " + currentCoins + ", 之後: " +
                      (currentCoins + achievement.rewardCoins));

            SaveAchievements();
            EventSystem.Trigger(EventNames.UpdateMainUI, null);
            return true;
        }
        else if (achievement == null)
        {
            Debug.LogError("[AchievementSystem] 嘗試領取不存在成就的獎勵: " + type);
        }
        else if (!achievement.unlocked)
        {
            Debug.LogWarning("[AchievementSystem] 嘗試領取未解鎖成就的獎勵: " + achievement.name);
        }
        else if (achievement.rewardClaimed)
        {
            Debug.Log("[AchievementSystem] 成就獎勵已被領取: " + achievement.name);
        }

        return false;
    }

    // 保存成就
    public void SaveAchievements()
    {
        string json = JsonUtility.ToJson(new AchievementDataWrapper { achievements = achievements });
        PlayerPrefs.SetString("Achievements", json);
        PlayerPrefs.Save();
    }

    // 加載成就
    public void LoadAchievements()
    {
        if (PlayerPrefs.HasKey("Achievements"))
        {
            string json = PlayerPrefs.GetString("Achievements");
            AchievementDataWrapper wrapper = JsonUtility.FromJson<AchievementDataWrapper>(json);
            if (wrapper != null && wrapper.achievements != null)
            {
                Debug.Log("[AchievementSystem] 從PlayerPrefs加載成就數據");
                // 合併保存的成就與初始化的成就
                foreach (var savedAchievement in wrapper.achievements)
                {
                    AchievementData achievement = GetAchievement(savedAchievement.type);
                    if (achievement != null)
                    {
                        achievement.unlocked = savedAchievement.unlocked;
                        achievement.rewardClaimed = savedAchievement.rewardClaimed;
                        Debug.Log("[AchievementSystem] 加載成就狀態: " + achievement.name +
                                  ", 已解鎖: " + achievement.unlocked +
                                  ", 獎勵已領取: " + achievement.rewardClaimed);
                    }
                }
            }
            else
            {
                Debug.LogWarning("[AchievementSystem] 無法解析保存的成就數據");
            }
        }
    }

    // 用於序列化的包裝類
    [System.Serializable]
    private class AchievementDataWrapper
    {
        public List<AchievementData> achievements;
    }
}