using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// 遊戲主控制器
/// 管理遊戲的核心邏輯，包括玩家生成、敵人生成、速度控制和距離計算等
/// </summary>
public class GameController : SingletonMono<GameController> 
{
    #region Public Fields
    [Header("相機設置")]
    public CameraFollow cameraFol;  // 相機跟隨組件
    
    [Header("速度控制設置")]
    public float speedAddEveryDistance = 300;  // 每隔多少距離增加一次速度
    public float speedAdd = 1;              // 每次增加的速度值
    public float speedMax = 20;                // 最大速度限制
    
    [Header("玩家設置")]
    private int selectPlayer;                   // 選擇的玩家索引
    public List<PlayerController> playerPref = new List<PlayerController>();  // 玩家預製體列表
    public Vector3 posStart;                   // 起始位置
    
    public EnemyController Enemy;              // 敵人控制器引用
    
    #endregion

    #region Private Fields
    private float distanceCheck;      // 距離檢查計數器
    #endregion

    [Header("神偷 Player")]
    public GameObject Role;
    
    #region Hidden Public Fields
    [HideInInspector]
    public int countAddSpeed;         // 速度增加次數統計
    [HideInInspector]
    public GameObject Player;         // 玩家遊戲對象
    public GameObject PlayerView;     // 玩家視圖對象
    [HideInInspector]
    public GameObject PlayerCam;      // 玩家相機對象
    #endregion
    
    /// <summary>
    /// 初始化遊戲控制器
    /// </summary>
    void Start()
    {
        // 從玩家偏好設置中獲取選擇的玩家索引
        selectPlayer = PlayerPrefs.GetInt("SelectPlayer");
        Debug.Log("[GameController] Start: Selected player index = " + selectPlayer);
        // 開始加載過程
        StartCoroutine(WaitLoading());
    }

    #region Loading Methods
    /// <summary>
    /// 等待加載完成的協程
    /// </summary>
    IEnumerator WaitLoading()
    {
        // 初始化玩家
        StartCoroutine(InitPlayer());
        yield break;
    }
    #endregion

    #region Player Management Methods
    /// <summary>
    /// 初始化玩家的協程
    /// </summary>
    IEnumerator InitPlayer()
    {
        // 實例化選擇的玩家預製體
        Player = Instantiate(playerPref[selectPlayer].gameObject, posStart, Quaternion.identity);
        Player.name = playerPref[selectPlayer].gameObject.name;
        Debug.Log("[GameController] InitPlayer: Player instantiated with name " + Player.name + "Postion " + Player.transform.position);
        
        // 設置相機跟隨目標
        cameraFol.target = Player.transform;

        // 實例化玩家相機  勝利失敗界面 顯示3D模型
        InstantiatePlayerCam();

    
        InstantiateEnemy();

        yield return 0;
        // 開始更新距離和速度
        StartCoroutine(UpdatePerDistance());
    }

    /// <summary>
    /// 實例化敵人
    /// </summary>
    public void InstantiateEnemy()
    {
        // 在起始位置前方10單位處生成敵人
        GameObject EnemySpawn = Instantiate(Enemy.gameObject, posStart + new Vector3(0, 0, -10), Quaternion.identity);
        Debug.Log("[GameController] InstantiateEnemy: Spawning enemy at position " + (posStart + new Vector3(0, 0, -10)));
    }

    /// <summary>
    /// 實例化玩家相機對象
    /// 用於在玩家死亡後顯示玩家模型
    /// </summary>
    void InstantiatePlayerCam()
    {
        // 實例化玩家預製體作為相機對象
        PlayerCam = Instantiate(Role.gameObject, PlayerView.transform.position, Quaternion.identity);
        // 銷毀動畫管理和角色控制器組件，防止衝突
        if (PlayerCam.GetComponent<RoleAnimationManager>())
        {
            DestroyImmediate(PlayerCam.GetComponent<RoleAnimationManager>());
        }
        // 設置名稱和父對象
        PlayerCam.name = "Player";
        PlayerCam.transform.parent = Instance.PlayerView.transform;
    }
    #endregion

    #region Distance and Speed Management Methods
    /// <summary>
    /// 根據距離更新遊戲速度的協程
    /// 隨著玩家前進距離增加，逐漸提高遊戲難度
    /// </summary>
    IEnumerator UpdatePerDistance()
    {
        while(true)
        {
            // 只有在遊戲進行中且玩家存活時才更新距離和速度
            if(PlayerGameAttribute.gameAttribute.pause == false && 
               PlayerGameAttribute.gameAttribute.isPlaying == true && 
               PlayerGameAttribute.gameAttribute.life > 0)
            {
                // 如果玩家Z坐標大於0（向前移動）
                if(PlayerController.Instance.transform.position.z > 0)
                {
                    // 增加遊戲距離（用於分數計算）
                    PlayerGameAttribute.gameAttribute.distance += PlayerGameAttribute.gameAttribute.speed * Time.deltaTime;
                    
                    // 增加距離檢查計數器
                    distanceCheck += PlayerGameAttribute.gameAttribute.speed * Time.deltaTime;
                    
                    // 如果達到增加速度的距離閾值
                    if(distanceCheck >= speedAddEveryDistance)
                    {
                        Debug.Log("[GameController] UpdatePerDistance: Increasing speed. Current speed: " + PlayerGameAttribute.gameAttribute.speed + ", adding: " + speedAdd);
                        // 增加遊戲速度（提高難度）
                        PlayerGameAttribute.gameAttribute.speed += speedAdd;
                        
                        // 限制最大速度，防止遊戲過於困難
                        if(PlayerGameAttribute.gameAttribute.speed >= speedMax)
                        {
                            PlayerGameAttribute.gameAttribute.speed = speedMax;
                            Debug.Log("[GameController] UpdatePerDistance: Max speed reached: " + speedMax);
                        }
                        
                        // 增加速度增加次數計數
                        countAddSpeed++;
                        Debug.Log("[GameController] UpdatePerDistance: Speed increased. Count: " + countAddSpeed + ", New speed: " + PlayerGameAttribute.gameAttribute.speed);
                        
                        // 重置距離檢查計數器，準備下一次速度增加
                        distanceCheck = 0;
                    }
                }
            }
            yield return 0;
        }
    }
    #endregion

    /// <summary>
    /// 重置遊戲的協程
    /// 處理遊戲結束邏輯
    /// </summary>
    public IEnumerator ResetGame()
    {
        // 設置遊戲狀態為非進行中
        if (PlayerGameAttribute.gameAttribute != null)
        {
            PlayerGameAttribute.gameAttribute.isPlaying = false;
            Debug.Log("[GameController] ResetGame: Game state set to not playing");
        }

        // 重置距離和速度計數器
        distanceCheck = 0;
        countAddSpeed = 0;
        // 顯示遊戲結束界面
        if (UIManager.Instance != null)
        {
            UIManager.Instance.Gameover();
            Debug.Log("[GameController] ResetGame: Game over UI displayed");
        }
        
        // 更新關卡成就
        if (AchievementSystem.Instance != null)
        {
            AchievementSystem.Instance.UpdateLevelAchievements();
        }
        
        yield return 0;
    }

}
