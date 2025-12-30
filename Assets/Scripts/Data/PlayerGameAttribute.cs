using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 玩家遊戲屬性管理器
/// 管理玩家在遊戲過程中的各種屬性和狀態，如速度、分數、生命值等
/// </summary>
public class PlayerGameAttribute : MonoBehaviour 
{
    #region Public Fields
    [Header("基礎屬性")]
    public float starterSpeed = 5;      // 角色初始速度
    [HideInInspector]
    public float distance;              // 已行走距離
    [HideInInspector]
    public float coin;                  // 當前獲得的金幣數
    [HideInInspector]
    public float Totalcoin;             // 總金幣數
    
    [Header("遊戲目標")]
    public int distanceToWin;              // 獲勝所需分數
    [HideInInspector]
    public int BestDistance;               // 最高分數記錄（當前累計）
    
    [HideInInspector]
    public bool isPlaying;              // 是否正在遊戲中
    [HideInInspector]
    public bool pause = false;          // 是否暫停
    public float multiplyValue;         // 金幣倍數值
    
    [Header("生命值")]
    public int lifeSave;                // 保存的生命值數量
    [HideInInspector]
    public float speed = 5;             // 當前速度
    public float life;                  // 當前生命值
    
    // 用於累計每個關卡的距離

    public  int totalBestScore = 0; // 所有關卡最佳距離的總和

    public  Dictionary<int, int> levelBestDistances = new Dictionary<int, int>(); // 每個關卡的最佳距離
    #endregion

    #region Public Static Fields
    /// <summary>
    /// 靜態實例，用於全局訪問玩家屬性
    /// </summary>
    public static PlayerGameAttribute gameAttribute;
    #endregion

    #region Hidden Public Fields
    [HideInInspector]
    public string SceneTitleToload = "MenuScene";  // 要加載的標題場景名稱
    #endregion
    
    /// <summary>
    /// 初始化玩家遊戲屬性
    /// </summary>
    void Start()
    {
        // 設置所有屬性
        gameAttribute = this;
        speed = starterSpeed;
        distance = 0;
        coin = 0;
        life = 1;
        lifeSave = GameData.LoadLife();
        Totalcoin = GameData.LoadCoin();
        BestDistance = GameData.LoadTotalBestScore(); // 修改：使用累計最佳分數
        
        pause = false;
        isPlaying = true;
        SceneTitleToload = "MenuScene";
        
        // 加載累計最佳分數
        totalBestScore = GameData.LoadTotalBestScore();
        
        // 加載每個關卡的最佳距離
        LoadLevelBestDistances();
        
        Debug.Log($"[PlayerGameAttribute] 初始狀態 - 速度: {speed}, 生命: {life}, 金幣: {Totalcoin}, 最高分: {BestDistance}, 累計最高分: {totalBestScore}");
    }

    #region Camera Methods
    /// <summary>
    /// 激活攝像機震動效果
    /// </summary>
    public void ActiveShakeCamera()
    {
        if (CameraFollow.instace != null)
        {
            CameraFollow.instace.ActiveShake();
        }
        else
        {
            Debug.LogWarning($"[PlayerGameAttribute] CameraFollow實例為空，無法激活震動效果");
        }
    }
    #endregion

    #region Game State Methods
    /// <summary>
    /// 設置遊戲暫停狀態
    /// </summary>
    /// <param name="isPause">是否暫停</param>
    public void Pause(bool isPause)
    {
        // 設置暫停變量
        bool oldPauseState = pause;
        pause = isPause;
        Debug.Log($"[PlayerGameAttribute] 遊戲暫停狀態變更: {oldPauseState} -> {pause}");
    }

    /// <summary>
    /// 恢復遊戲（取消暫停）
    /// </summary>
    public void Resume()
    {
        // 恢復遊戲
        bool oldPauseState = pause;
        pause = false;
        Debug.Log($"[PlayerGameAttribute] 恢復遊戲: {oldPauseState} -> {pause}");
    }
    #endregion

    #region Level Distance Management
    /// <summary>
    /// 保存當前關卡的最佳距離
    /// </summary>
    /// <param name="level">關卡編號</param>
    /// <param name="distance">距離</param>
    public void SaveLevelBestDistance(int level, int distance)
    {
        if (!levelBestDistances.ContainsKey(level) || levelBestDistances[level] < distance)
        {
            levelBestDistances[level] = distance;
            GameData.SaveLevelBestDistance(level, distance);
            UpdateTotalBestScore();
        }
    }
    
    /// <summary>
    /// 加載所有關卡的最佳距離
    /// </summary>
    private void LoadLevelBestDistances()
    {
        levelBestDistances = GameData.LoadAllLevelBestDistances();
        UpdateTotalBestScore();
    }
    
    /// <summary>
    /// 更新累計最佳分數
    /// </summary>
    private void UpdateTotalBestScore()
    {
        totalBestScore = 0;
        foreach (var kvp in levelBestDistances)
        {
            totalBestScore += kvp.Value;
        }
        Debug.Log($"[PlayerGameAttribute] 累計最佳分數更新為: {totalBestScore}");
        GameData.SaveTotalBestScore(totalBestScore);
        BestDistance = totalBestScore; // 同步BestDistance為累計值
    }
    #endregion

    #region Reset Methods
    /// <summary>
    /// 重置所有屬性（角色死亡時調用）
    /// </summary>
    public void Reset()
    {
        Debug.Log($"[PlayerGameAttribute] 開始重置玩家屬性 - 當前距離: {distance}, 金幣: {coin}");
        
        // 更新當前關卡的最佳距離
        if (LevelSystemManager.Instance != null)
        {
            int currentLevel = LevelSystemManager.Instance.CurrentLevel;
            if (distance > 0) // 只有當距離大於0時才保存
            {
                SaveLevelBestDistance(currentLevel, (int)distance);
            }
        }
        
        // 重置所有屬性當角色死亡時
        speed = starterSpeed;
        float oldDistance = distance;
        float oldCoin = coin;
        
        distance = 0;
        coin = 0;
        life = 1;
        pause = false;
        isPlaying = true;
        
        Debug.Log($"[PlayerGameAttribute] 屬性重置完成 - 距離: {oldDistance} -> {distance}, 金幣: {oldCoin} -> {coin}");
        
        // 調用遊戲結束處理
        if (UIManager.Instance != null)
        {
            Debug.Log($"[PlayerGameAttribute] 調用UIManager.Gameover()");
            UIManager.Instance.Gameover();
        }
        else
        {
            Debug.LogWarning($"[PlayerGameAttribute] UIManager實例為空");
        }
        
        if (PlayerController.Instance != null)
        {
            Debug.Log($"[PlayerGameAttribute] 重置PlayerController");
            PlayerController.Instance.Reset();
            PlayerController.Instance.timeJump = 0;
            PlayerController.Instance.timeMagnet = 0;
            PlayerController.Instance.timeMultiply = 0;
        }
        else
        {
            Debug.LogWarning($"[PlayerGameAttribute] PlayerController實例為空");
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.Reset();
        }
        
        if (TriggerItem.instance != null)
        {
            TriggerItem.instance.Reset();
        }
        
        Debug.Log($"[PlayerGameAttribute] 重置流程完成");
    }

    /// <summary>
    /// 復活處理
    /// </summary>
    public void Revival()
    {
        Debug.Log($"[PlayerGameAttribute] 開始復活流程 - 當前生命: {life}, 速度: {speed}");
        
        // 恢復速度（考慮遊戲進度）
        speed = starterSpeed;
        if (GameController.Instance != null)
        {
            speed += GameController.Instance.countAddSpeed * GameController.Instance.speedAdd;
            if (speed > GameController.Instance.speedMax)
            {
                speed = GameController.Instance.speedMax;
            }
        }
        
        float oldLife = life;
        life = 1;
        pause = false;
        isPlaying = true;
        
        Debug.Log($"[PlayerGameAttribute] 復活完成 - 生命: {oldLife} -> {life}, 速度: {speed}");
        
        // 重置相關組件
        if (TriggerItem.instance != null)
        {
            Debug.Log($"[PlayerGameAttribute] 重置TriggerItem");
            TriggerItem.instance.Reset();
        }
        
        if (PlayerController.Instance != null)
        {
            Debug.Log($"[PlayerGameAttribute] 重置PlayerController");
            PlayerController.Instance.Reset();
            PlayerController.Instance.timeJump = 0;
            PlayerController.Instance.timeMagnet = 0;
            PlayerController.Instance.timeMultiply = 0;
        }

        if (UIManager.Instance != null)
        {
            Debug.Log($"[PlayerGameAttribute] 重置UIManager");
            UIManager.Instance.Reset();
        }
        
        Debug.Log($"[PlayerGameAttribute] 復活流程完成");
    }
    #endregion

    private float time = 0f;
    void Update()
    {
        time += Time.deltaTime;
        if (time < 2f)
        {
            return;
        }
        time = 0f;
        // 更新成就系統
        if (AchievementSystem.Instance != null)
        {
            // 使用累計最佳距離記錄而非當前關卡距離
            AchievementSystem.Instance.UpdateDistanceAchievements(totalBestScore);
            AchievementSystem.Instance.UpdateCoinAchievements();
        }
    }
}
