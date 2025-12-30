using UnityEngine;

// 添加必要的組件依賴：膠囊碰撞體、剛體、動畫控制器
[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Animator))]
public class EnemyController : MonoBehaviour
{
    // 單例實例，用於全局訪問敵人控制器
    public static EnemyController instance;
    
    // 碰撞玩家時減少的生命值
    [HideInInspector]
    public int decreaseLife = 1;
    
    // 敵人與玩家之間的默認距離
    [HideInInspector]
    public float DistanceEnemy = 1.5f;
    
    // 第一次接近玩家時的距離
    [HideInInspector]
    public float FirsHitPlayerDistanceEnemy = 1.5f;
    
    // 第二次接近玩家時的距離
    [HideInInspector]
    public float SecondHitPlayerDistanceEnemy = 1f;
    
    // 第三次接近玩家時的距離（最終追上）
    [HideInInspector]
    public float ThirdHitPlayerDistanceEnemy = -1f;
    
    // 追捕動畫期間攝像機的距離
    [HideInInspector]
    public float DistanceAnimationCamera = -5;
    
    // 抓住玩家時敵人的位置偏移
    public Vector3 PosEnemyWhenArrestPlayer = new Vector3(0.1f, 0f, 0f);
    
    // 聲音資源：遠處警察聲音和抓捕玩家的聲音
    public AudioClip FarPolice, ArrestPlayer;

    // 私有變量定義
    private float SpeedEnemy;                      // 敵人移動速度
    public bool mesh = true;                       // 是否顯示模型網格
    private Vector3 posEnemy;                      // 敵人目標位置
    private float DurationEnemy = 20;              // 敵人行為週期時間
    private float Count;                           // 當前計數器
    private float distance;                        // 實際使用的距離參數
    private float hideMesh = 5;                    // 隱藏模型的距離閾值
    private int hitPlayer;                         // 擊中玩家次數統計
    public bool statusPlay = true;                 // 敵人是否處於活動狀態
    private float PlayerDist;                      // 與玩家的實際距離
    private float DefaultDistanceCamera;           // 默認攝像機距離
    void Start()
    {
        // 初始化單例
        instance = this;
        // 顯示敵人模型
        ShowMesh();
        DistanceEnemy = 1.5f;
        FirsHitPlayerDistanceEnemy = 1.3f;
        SecondHitPlayerDistanceEnemy = 1.1f;
        ThirdHitPlayerDistanceEnemy = -1f;
        // 設置初始速度和距離參數
        SpeedEnemy = PlayerGameAttribute.gameAttribute.speed;
        Count = DurationEnemy;
        distance = DistanceEnemy;
        Debug.Log("[EnemyController] Start: Initial Enemy speed = " + SpeedEnemy + ",Enemy distance = " + distance +"Enemy Position "+ transform.position);
        
        // 設置攝像機跟隨距離
        if (CameraFollow.instace)
        {
            DefaultDistanceCamera = CameraFollow.instace.distance;
            CameraFollow.instace.distance = DistanceAnimationCamera;
            Debug.Log("[EnemyController] Start: Camera distance changed from " + DefaultDistanceCamera + " to " + DistanceAnimationCamera);
        }
        
        // 播放遠處警察聲音
        if (SoundManager.Instance && statusPlay)
        {
            if (FarPolice != null)
            {
                SoundManager.Instance.PlayingAudioClip(FarPolice);
            }
        }
    }
    

    // 重新開始遊戲邏輯
    public void ReStart()
    {
        Debug.Log("[EnemyController] ReStart: Restarting enemy behavior");
        ShowMesh();
        
        // 重置敵人位置到玩家後方合理距離
        if (GameController.Instance != null && PlayerController.Instance != null)
        {
            Vector3 playerPosition = PlayerController.Instance.transform.position;
            transform.position = new Vector3(
                playerPosition.x + 1.8f,  // 玩家右側一點
                playerPosition.y + 2,     // 稍高一點
                playerPosition.z - 10);   // 玩家後方10個單位
            Debug.Log("[EnemyController] ReStart: Enemy position reset to " + transform.position);
        }
        else
        {
            // 重置敵人位置
            transform.position = new Vector3(
                GameController.Instance.posStart.x + 1.8f,
                GameController.Instance.posStart.y + 2,
                GameController.Instance.posStart.z + 505);
            Debug.Log("[EnemyController] ReStart: Enemy position reset to default " + transform.position);
        }
        
        // 播放聲音和設置攝像機
        if (SoundManager.Instance && statusPlay)
        {
            if (FarPolice != null)
            {
                SoundManager.Instance.PlayingAudioClip(FarPolice);
                Debug.Log("[EnemyController] ReStart: Playing far police sound");
            }
        }
        if (CameraFollow.instace)
        {
            DefaultDistanceCamera = CameraFollow.instace.distance;
            CameraFollow.instace.distance = DistanceAnimationCamera;
            Debug.Log("[EnemyController] ReStart: Camera distance changed from " + DefaultDistanceCamera + " to " + DistanceAnimationCamera);
        }
        
        // 重置狀態
        statusPlay = true;
        SpeedEnemy = PlayerGameAttribute.gameAttribute.speed;
        Count = DurationEnemy;
        distance = DistanceEnemy;
        hitPlayer = 0; // 重置擊中計數
        GetComponent<Animator>().SetBool("IsCatch", false);
        Debug.Log("[EnemyController] ReStart: Status reset. Speed = " + SpeedEnemy + ", Distance = " + distance);

    }

    

    // 執行抓捕玩家的動作
    public void IsSArrest()
    {
        GetComponent<Animator>().SetBool("IsCatch", true);
        GetComponent<Animator>().PlayInFixedTime("IsCatch");
        statusPlay = false;
        
        // 播放抓捕音效並減少玩家生命值
        if (ArrestPlayer != null)
        {
            SoundManager.Instance.PlayingAudioClip(ArrestPlayer);
        }
        
        PlayerGameAttribute.gameAttribute.life -= decreaseLife;
        Debug.Log("[EnemyController] IsSArrest: Decreasing player life by " + decreaseLife + ". New life value: " + PlayerGameAttribute.gameAttribute.life);
        PlayerGameAttribute.gameAttribute.ActiveShakeCamera();
    }

    // 完整的抓捕流程
    public void Arrest()
    {
        statusPlay = false;
        
        if (SoundManager.Instance && statusPlay)
        {
            if (ArrestPlayer != null)
            {
                SoundManager.Instance.PlayingAudioClip(ArrestPlayer);
                Debug.Log("[EnemyController] Arrest: Playing arrest player sound");
            }
        }
        
        IsSArrest();
        transform.position = Vector3.MoveTowards(
            transform.position,
            GameController.Instance.Player.transform.position + PosEnemyWhenArrestPlayer,
            SpeedEnemy);

        PlayerGameAttribute.gameAttribute.life -= decreaseLife;
        Debug.Log("[EnemyController] Arrest: Decreasing player life by " + decreaseLife + ". New life value: " + PlayerGameAttribute.gameAttribute.life);
        PlayerGameAttribute.gameAttribute.ActiveShakeCamera();
    }

    // 重置距離和速度相關參數
    public void ResetCount()
    {
        if (statusPlay)
        {
            SpeedEnemy = PlayerGameAttribute.gameAttribute.speed;
            Debug.Log("[EnemyController] ResetCount: Speed updated to " + SpeedEnemy);

            if (Count >= 6 && Count <= 20)
            {
                // 根據擊中次數調整追蹤距離
                if (hitPlayer == 2)
                {
                    if (distance > 1.2)
                    {
                        distance = ThirdHitPlayerDistanceEnemy;
                        Debug.Log($"[EnemyController] Enemy 接近玩家 遊戲失敗 " + distance);
                        Debug.Log("[EnemyController] ResetCount: Hit player 2 times, setting distance to third hit distance: " + distance);
                    }
                    hitPlayer = 0;
                }
                if (hitPlayer == 1)
                {
                    if (distance > 2.2)
                    {
                        distance = SecondHitPlayerDistanceEnemy;
                        Debug.Log("[EnemyController] ResetCount: Hit player 1 time, setting distance to second hit distance: " + distance);
                    }
                    hitPlayer = 2;
                }
                if (hitPlayer == 0)
                {
                    if (distance > 3.2)
                    {
                        // 播放警報聲並調整攝像機距離
                        if (SoundManager.Instance && statusPlay)
                        {
                            if (FarPolice != null)
                            {
                                SoundManager.Instance.PlayingAudioClip(FarPolice);
                                Debug.Log("[EnemyController] ResetCount: Playing far police sound for first hit");
                            }
                        }
                        distance = FirsHitPlayerDistanceEnemy;
                        if (CameraFollow.instace)
                        {
                            DefaultDistanceCamera = CameraFollow.instace.distance;
                            CameraFollow.instace.distance = DistanceAnimationCamera;
                            Debug.Log("[EnemyController] ResetCount: Camera distance changed for first hit from " + DefaultDistanceCamera + " to " + DistanceAnimationCamera);
                        }
                        Debug.Log("[EnemyController] ResetCount: First hit player, setting distance to first hit distance: " + distance);
                    }
                    hitPlayer = 1;
                }
            }
            
            // 重置計數器
            if (Count <= 2)
            {
                Count = DurationEnemy;
                Debug.Log("[EnemyController] ResetCount: Count reset to " + Count);
            }
        }
    }

    void Update()
    {
        // 主要更新邏輯
        if (!PlayerGameAttribute.gameAttribute.pause && statusPlay)
        {
            // 計算與玩家的距離
            PlayerDist = Vector3.Distance(GameController.Instance.Player.transform.position, transform.position);

            // 平滑移動敵人朝向玩家
            posEnemy.x = Mathf.Lerp(posEnemy.x, GameController.Instance.Player.transform.position.x, 15 * Time.deltaTime);
            posEnemy.y = Mathf.Lerp(posEnemy.y, GameController.Instance.Player.transform.position.y, 10 * Time.deltaTime);
            posEnemy.z = Mathf.Lerp(posEnemy.z, GameController.Instance.Player.transform.position.z - distance, 5 * Time.deltaTime);
            transform.position = Vector3.MoveTowards(transform.position, posEnemy, SpeedEnemy);

            // 更新計數器和相關參數
            if (Count > 1)
            {
                Count -= Time.deltaTime;
                if (Count < 5)
                {
                    // 恢復攝像機距離和減速
                    if (CameraFollow.instace)
                    {
                        if (CameraFollow.instace.distance != DefaultDistanceCamera)
                        {
                            CameraFollow.instace.distance = DefaultDistanceCamera;
                            Debug.Log("[EnemyController] Update: Camera distance restored to default: " + DefaultDistanceCamera);
                        }
                    }
                    if (SpeedEnemy > 1)
                    {
                        SpeedEnemy -= Time.deltaTime;
                        // Debug.Log("[EnemyController] Update: Speed decreased to " + SpeedEnemy);
                    }
                    distance += Time.deltaTime;
                    // Debug.Log("[EnemyController] Update: Distance increased to " + distance);
                }
            }
         //   Debug.Log($"[EnemyController] Update: Player distance: " + PlayerDist + ", Speed: " + SpeedEnemy + ", Distance: " + distance + ", Count: " + Count + "position "+ transform.position );
            
            // 控制模型顯示/隱藏
            if (PlayerDist > hideMesh)
            {
                HideMesh();
            }
            else
            {
                ShowMesh();
            }
        }
    }

    // 顯示敵人模型
    public void ShowMesh()
    {
        if (!mesh && !PlayerGameAttribute.gameAttribute.pause)
        {
            mesh = true;
            foreach (Transform tran in transform)
                tran.gameObject.SetActive(true);
        }
    }

    // 隱藏敵人模型
    public void HideMesh()
    {
        if (mesh)
        {
            mesh = false;
            foreach (Transform tran in transform)
                tran.gameObject.SetActive(false);
        }
    }
}
