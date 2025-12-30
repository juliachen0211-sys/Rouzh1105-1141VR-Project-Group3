using UnityEngine;
using System.Collections;


/// <summary>
/// 觸發物品類
/// 管理遊戲中的各種物品行為，包括金幣、障礙物、道具等
/// </summary>
public class TriggerItem : MonoBehaviour
{
    #region Public Fields
    [Header("基礎屬性")]
    public float scoreAdd;              // 分數增加（用於金幣）
    public int decreaseLife;            // 減少生命值（用於障礙物）
    [HideInInspector] public int itemID; // 物品ID
    public float speedMove;             // 移動速度（用於移動障礙物）
    public float duration;              // 持續時間（用於道具）
    public float itemEffectValue;       // 物品效果值（如星星=速度，倍數道具=倍數值）
    public ItemCoinRotate itemRotate;   // 物品旋轉組件
    public GameObject effectHit;        // 碰撞效果

    [Header("燈光和音效")]
    public GameObject listLights;       // 燈光列表
    public AudioClip audioHorn;         // 喇叭音效
    [Range(0, 100)] public int percentPlay = 100; // 播放概率
    [HideInInspector] public bool statusPlay = true; // 播放狀態

    [Header("物品設置")]
    public bool itemActive = true;      // 物品是否激活
    public Color colorPattern;          // 顏色模式（用於Gizmos顯示）

    /// <summary>
    /// 物品類型枚舉
    /// </summary>
    public enum TypeItem
    {
        Null,              // 空類型
        Coin,              // 金幣
        Obstacle,          // 障礙物
        Obstacle_Roll,     // 滾動障礙物
        ItemJump,          // 跳躍道具
        ItemSprint,        // 衝刺道具
        ItemMagnet,        // 磁鐵道具
        ItemMultiply,      // 倍數道具
        Moving_Obstacle,   // 移動障礙物
        ItemShield,        // 護盾道具
        ItemSpecial,       // 特殊道具
        Enemy             // 敵人
    }

    public TypeItem typeItem;           // 物品類型
    #endregion

    #region Hidden Public Fields
    [HideInInspector] public bool useAbsorb = false; // 是否使用吸收功能
    #endregion

    #region Private Fields
    public static TriggerItem instance; // 單例實例
    bool Mesh = true;                   // 網格顯示狀態
    bool IsMoving = false;              // 是否正在移動
    float count = 8;                    // 計數器
    #endregion

    #region Unity Lifecycle Methods
    /// <summary>
    /// 初始化觸發物品
    /// </summary>
    void Start()
    {
        instance = this;
        Mesh = true;
        itemActive = true;
        
        // 激活所有子物體的物品
        if (transform.childCount > 0)
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                if (transform.GetChild(i).GetComponent<TriggerItem>())
                {
                    transform.GetChild(i).GetComponent<TriggerItem>().itemActive = true;
                }
            }
        }
    }
    #endregion

    #region Collision Methods
    /// <summary>
    /// 觸發器碰撞事件
    /// </summary>
    /// <param name="col">碰撞的Collider</param>
    void OnTriggerEnter(Collider col)
    {
        // 移動障礙物碰到其他物品時的處理
        if (GetComponent<Collider>() && typeItem == TypeItem.Moving_Obstacle && itemActive)
        {
            if (col.tag == "Item")
            {
                Debug.Log("[TriggerItem] OnTriggerEnter: Moving obstacle collided with item");
                if (col.GetComponent<TriggerItem>())
                {
                    col.GetComponent<TriggerItem>().HitObstacle();
                }
            }
        }
    }
    #endregion

    #region Item Effect Methods
    /// <summary>
    /// 物品獲取處理
    /// 根據物品類型執行相應的效果
    /// </summary>
    /// <param name="AddMultiplyTime">增加的倍數時間</param>
    /// <param name="AddMagnetTime">增加的磁鐵時間</param>
    /// <param name="AddShieldTime">增加的護盾時間</param>
    public void ItemGet(float AddMultiplyTime, float AddMagnetTime, float AddShieldTime)
    {
        float MultiplierTime = AddMultiplyTime;
        float MagnetTime = AddMagnetTime;
        float PowerTime = AddShieldTime;

        if (itemActive)
        {
            switch (typeItem)
            {
                case TypeItem.Coin:
                    HitCoin();
                    // 播放獲取金幣音效
                    SoundManager.Instance.PlayingSound("GetCoin");
                    break;
                    
                case TypeItem.Obstacle:
                    HitObstacle();
                    // 播放碰撞音效
                    SoundManager.Instance.PlayingSound("HitOBJ");
                    break;
                
                case TypeItem.ItemMagnet:
                    {
                        float sum = duration + MagnetTime;
                        PlayerController.Instance.Magnet(sum);
                        // 播放獲取道具音效
                        SoundManager.Instance.PlayingSound("GetItem");
                        HideObj();
                        initEffect(effectHit);
                        break;
                    }
                    
                case TypeItem.ItemJump:
                    {
                        PlayerController.Instance.JumpDouble(duration);
                        // 播放獲取道具音效
                        SoundManager.Instance.PlayingSound("GetItem");
                        HideObj();
                        initEffect(effectHit);
                        break;
                    }
                    
                case TypeItem.ItemMultiply:
                    {
                        PlayerController.Instance.Multiply(duration);
                        float sum = itemEffectValue + MultiplierTime;
                        PlayerGameAttribute.gameAttribute.multiplyValue = sum;
                        // 播放獲取道具音效
                        SoundManager.Instance.PlayingSound("GetItem");
                        HideObj();
                        initEffect(effectHit);
                        break;
                    }
                    
                case TypeItem.Moving_Obstacle:
                    HitObstacle();
                    // 播放碰撞音效
                    SoundManager.Instance.PlayingSound("HitOBJ");
                    break;
                    
                case TypeItem.ItemShield:
                    {
                        float sum = duration + PowerTime;
                        PlayerController.Instance.ItemImmortality(sum);
                        SoundManager.Instance.PlayingSound("GetItem");
                        HideObj();
                        initEffect(effectHit);
                        break;
                    }
            }
        }
    }

    /// <summary>
    /// 使用移動物品功能
    /// </summary>
    public void UseMovingItem()
    {
      //  Debug.Log("[TriggerItem] UseMovingItem: Activating moving item");
        // 關閉燈光並設置播放狀態
        if (listLights != null && statusPlay && itemActive)
        {
            listLights.SetActive(false);
            statusPlay = false;
        }

        StartCoroutine(MovingItem());
    }
    #endregion

    #region Mesh Control Methods
    /// <summary>
    /// 顯示網格
    /// </summary>
    public void ShowMesh()
    {
        if (!Mesh)
        {
            Mesh = true;
            foreach (Transform tran in transform) 
                tran.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 隱藏網格
    /// </summary>
    public void HideMesh()
    {
        if (Mesh)
        {
            Mesh = false;
            foreach (Transform tran in transform) 
                tran.gameObject.SetActive(false);
        }
    }
    #endregion

    #region Movement Methods
    /// <summary>
    /// 移動物品協程
    /// </summary>
    IEnumerator MovingItem()
    {
        while (itemActive && !PlayerGameAttribute.gameAttribute.pause)
        {
            transform.Translate(Vector3.back * speedMove * Time.deltaTime);
            yield return 0;
        }
     //   Debug.Log("[TriggerItem] MovingItem: Movement coroutine ended");
    }
    #endregion

    #region Unity Update Methods
    /// <summary>
    /// 固定更新
    /// 處理移動障礙物的燈光和音效
    /// </summary>
    private void FixedUpdate()
    {
        // 當計數器歸零且物品激活且有玩家對象且未播放狀態且為移動障礙物時
        if (count <= 0 && itemActive && GameController.Instance.Player && !statusPlay &&
            typeItem == TypeItem.Moving_Obstacle)
        {
            // 計算與玩家的距離
            float PlayerDist = Vector3.Distance(GameController.Instance.Player.transform.position, transform.position);

            // 如果距離小於12單位
            if (PlayerDist < 12)
            {
                // 根據概率播放喇叭音效和開啟燈光
                int ran = Random.Range(0, 100);
                if (ran < percentPlay)
                {
                    if (audioHorn != null) SoundManager.Instance.SFXSound.PlayOneShot(audioHorn);
                    if (listLights != null) listLights.SetActive(true);
                    statusPlay = true;
                //    Debug.Log("[TriggerItem] FixedUpdate: Horn sound played and lights activated");
                }
            }
        }
    }

    /// <summary>
    /// 每幀更新
    /// </summary>
    private void Update()
    {
        // 移動障礙物計數器遞減
        if (count > 0 && typeItem == TypeItem.Moving_Obstacle && itemActive)
        {
            count -= Time.deltaTime;
        }

        // 根據激活狀態顯示或隱藏網格
        if (itemActive)
        {
            ShowMesh();
        }

        if (!itemActive)
        {
            HideMesh();
        }

        // 處理暫停狀態下的移動協程
        if (PlayerGameAttribute.gameAttribute && itemActive)
        {
            if (PlayerGameAttribute.gameAttribute.pause)
            {
                if (!IsMoving)
                {
                    StopAllCoroutines();
                    IsMoving = true;
                }
            }
            else
            {
                if (IsMoving)
                {
                    StartCoroutine(MovingItem());
                    IsMoving = false;
                }
            }
        }
    }
    #endregion

    #region Item Interaction Methods
    /// <summary>
    /// 碰撞到金幣的處理
    /// </summary>
    private void HitCoin()
    {
     //   Debug.Log("[TriggerItem] HitCoin: Coin collected");
        // 根據是否處於倍數狀態計算金幣數量
        if (PlayerController.Instance.isMultiply == false)
        {
            PlayerGameAttribute.gameAttribute.coin += scoreAdd;
         //   Debug.Log("[TriggerItem] HitCoin: Added " + scoreAdd + " coins. Total: " + PlayerGameAttribute.gameAttribute.coin);
        }
        else
        {
            float multipliedCoins = (scoreAdd) * PlayerGameAttribute.gameAttribute.multiplyValue;
            PlayerGameAttribute.gameAttribute.coin += multipliedCoins;
        //    Debug.Log("[TriggerItem] HitCoin: Added " + multipliedCoins + " coins (multiplied). Total: " + PlayerGameAttribute.gameAttribute.coin);
        }

        initEffectCoin(effectHit);
        HideObj();
    }

    /// <summary>
    /// 碰撞到障礙物的處理
    /// </summary>
    private void HitObstacle()
    {
        Debug.Log("[TriggerItem] HitObstacle: Hit obstacle of type " + typeItem);
        statusPlay = false;
        if (listLights != null) listLights.SetActive(false);
        count = 50;

        // 如果玩家不處於無敵狀態，則減少生命值
        if (!PlayerController.Instance.IsImmortality)
        {
            PlayerGameAttribute.gameAttribute.life -= decreaseLife;
            PlayerGameAttribute.gameAttribute.ActiveShakeCamera();
            Debug.Log($"碰到障礙物  死亡  " + gameObject.name);
            Debug.Log("[TriggerItem] HitObstacle: Decreased player life by " + decreaseLife + ". Remaining life: " + PlayerGameAttribute.gameAttribute.life);
        }

        // 隱藏物體並激活攝像機震動
        if (!PlayerController.Instance.IsImmortality)
        {
            HideObj();
            PlayerGameAttribute.gameAttribute.ActiveShakeCamera();
        }

        if (PlayerController.Instance.IsImmortality)
        {
            HideObj();
            PlayerGameAttribute.gameAttribute.ActiveShakeCamera();
        }
    }
    #endregion

    #region Effect Methods
    /// <summary>
    /// 初始化效果
    /// </summary>
    /// <param name="prefab">效果預製體</param>
    private void initEffect(GameObject prefab)
    {
       // Debug.Log("[TriggerItem] initEffect: Initializing effect");
        GameObject go =
            (GameObject)Instantiate(prefab, PlayerController.Instance.transform.position, Quaternion.identity);
        go.transform.parent = PlayerController.Instance.transform;
        go.transform.localPosition = new Vector3(go.transform.localPosition.x, go.transform.localPosition.y + 1f,
            go.transform.localPosition.z);
    }

    /// <summary>
    /// 初始化金幣效果
    /// </summary>
    /// <param name="prefab">效果預製體</param>
    private void initEffectCoin(GameObject prefab)
    {
      //  Debug.Log("[TriggerItem] initEffectCoin: Initializing coin effect");
        // 如果玩家開啟了磁鐵，則在磁鐵位置生成效果
        if (PlayerController.Instance.magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet &&
            PlayerController.Instance.magnetCollider.activeInHierarchy)
        {
            GameObject go = (GameObject)Instantiate(prefab,
                PlayerController.Instance.magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet.transform.position,
                Quaternion.identity);
            go.transform.parent = PlayerController.Instance.transform;
        }
        else
        {
            initEffect(prefab);
        }
    }
    #endregion

    #region Magnet Methods
    /// <summary>
    /// 使用吸收功能協程
    /// </summary>
    /// <param name="targetObj">目標對象</param>
    public IEnumerator UseAbsorb(GameObject targetObj)
    {
        bool isLoop = true;
        useAbsorb = true;
        while (isLoop)
        {
            // 平滑移動物品向目標位置
            this.transform.position = Vector3.Lerp(this.transform.position, targetObj.transform.position,
                PlayerGameAttribute.gameAttribute.speed * 2f * Time.smoothDeltaTime);
                
            // 如果距離足夠近，則獲取金幣
            if (Vector3.Distance(this.transform.position, targetObj.transform.position) < 0.6f)
            {
                isLoop = false;
                SoundManager.Instance.PlayingSound("GetCoin");
                HitCoin();
            }

            yield return 0;
        }

        Reset();
        StopCoroutine("UseAbsorb");
        yield return 0;
    }
    #endregion

    #region Object Management Methods
    /// <summary>
    /// 隱藏物體
    /// </summary>
    public void HideObj()
    {
        if (useAbsorb == false)
        {
            this.transform.localPosition = new Vector3(-100, -100, -100);
        }
    }

    /// <summary>
    /// 重置物體狀態
    /// </summary>
    public void Reset()
    {
        if (gameObject != null)
            this.transform.position = new Vector3(-100, -100, -100);
        if (gameObject != null)
            itemActive = false;
        if (gameObject != null)
            useAbsorb = false;
        if (gameObject != null)
            statusPlay = false;
        if (gameObject != null)
            if (listLights != null)
                listLights.SetActive(false);
    }
    #endregion

    #region Gizmos
    public float distanceZ = 1;
    public bool ShowGizmo = true;

#if UNITY_EDITOR
    /// <summary>
    /// 在編輯器中繪製 Gizmos 輔助線
    /// </summary>
    void OnDrawGizmos()
    {
        // 註釋掉的 Gizmos 繪製代碼
        // if (ShowGizmo)
        // {
        //     Gizmos.color =  colorPattern;
        //     if (distanceZ > 2)
        //     {
        //         Gizmos.DrawCube(transform.position + new Vector3(0, 0.5f, distanceZ / 2), new Vector3(2f, 1, distanceZ));
        //     }
        //     else
        //     {
        //         Gizmos.DrawCube(transform.position + new Vector3(0, 0.5f, 0), new Vector3(2f, 1, distanceZ));
        //     }
        // }
    }
#endif
    #endregion
}
