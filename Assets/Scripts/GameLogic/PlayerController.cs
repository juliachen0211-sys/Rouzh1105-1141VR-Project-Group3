using UnityEngine;
using System.Collections;
using System.Net.NetworkInformation;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;


[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(RoleAnimationManager))]
public class PlayerController : SingletonMono<PlayerController>
{
    #region Enums

    /// <summary>
    /// 輸入方向枚舉
    /// </summary>
    public enum DirectionInput
    {
        Null, // 無輸入
        Left, // 左
        Right, // 右
        Up, // 上（跳躍）
        Down // 下（下滑）
    }

    /// <summary>
    /// 玩家當前位置枚舉
    /// </summary>
    public enum Position
    {
        Middle, // 中間跑道
        Left, // 左側跑道
        Right // 右側跑道
    }

    #endregion

    #region Public Fields

    public CoinRotation coinRotate; // 金幣旋轉組件
    public GameObject magnetCollider; // 磁鐵碰撞體
    private float speedMove = 5; // 移動速度
    private float gravity = 20; // 重力值
    private float jumpValue = 8; // 跳躍力度

    private float ImmortalityTimeWhenRevived = 2; // 復活時無敵時間
    public GameObject ImmortalityEffect; // 無敵效果對象

    [Header("道具持續時間設置")] public float AddMultiplyTime = 0; // 增加倍數道具時間
    public float CurrentAddMultiplyTime = 0; // 當前倍數道具時間
    public float AddMultiplyTimeMax = 15; // 最大倍數道具時間

    public float AddMagnetTime = 0; // 增加磁鐵道具時間
    public float CurrentAddMagnetTime = 0; // 當前磁鐵道具時間
    public float AddMagnetTimeMax = 15; // 最大磁鐵道具時間

    public float AddShieldTime = 0; // 增加護盾道具時間
    public float CurrentAddShieldTime = 0; // 當前護盾道具時間
    public float AddShieldTimeMax = 15; // 最大護盾道具時間
    
    #endregion

    #region Hidden Public Fields


    private bool isDoubleJump; // 是否可以二段跳
    [HideInInspector] public bool isMultiply; // 是否處於倍數狀態
    private CharacterController characterController; // 角色控制器組件
    [HideInInspector] public float timeMagnet; // 磁鐵剩餘時間
    [HideInInspector] public float _ImmortalityTime; // 無敵剩餘時間
    [HideInInspector] public bool IsImmortality = false; // 是否無敵
    private bool IsImmortalityAnimation = false; // 是否播放無敵動畫
    [HideInInspector] public float timeMultiply; // 倍數道具剩餘時間
    [HideInInspector] public float timeJump; // 跳躍道具剩餘時間


    #endregion

    #region Private Fields

    public bool activeInput; // 是否激活輸入
    private bool jumpSecond; // 是否可以二段跳
    private Vector3 moveDir; // 移動方向向量
    private Vector2 currentPos; // 當前觸摸位置
    private Position positionStand; // 玩家站立位置
    private DirectionInput directInput; // 輸入方向
    private RoleAnimationManager _roleAnimationManager; // 動畫管理器
    private Vector3 direction; // 方向向量

    float gravitysave; // 重力保存值
    [HideInInspector] public bool ControlSpecial = false; // 是否特殊控制
    [HideInInspector] public bool ColActivate = false; // 是否激活碰撞
    [HideInInspector] public bool IsArrest = true; // 是否被捕獲
    bool StopPlayer = false; // 是否停止玩家
    private bool checkSideCollision; // 是否檢測側面碰撞
    private float countDeleyInput; // 輸入延遲計數
    private Vector3 deathPosition; // 死亡位置
    #endregion

    #region Item Collision Methods

    /// <summary>
    /// 加載數據，設置道具默認時間
    /// </summary>
    public void LoadData()
    {
        CurrentAddMultiplyTime = 0;
        CurrentAddMagnetTime = 0;
        CurrentAddShieldTime = 0;
    }

    /// <summary>
    /// 觸發器碰撞檢測
    /// </summary>
    void OnTriggerEnter(Collider col)
    {
        if (ColActivate)
        {
            // 檢測物品碰撞
            if (col.tag == "Item")
            {
                if (col.GetComponent<TriggerItem>())
                {
                    // 處理吸收效果
                    if (col.GetComponent<TriggerItem>().useAbsorb)
                    {
                        col.GetComponent<TriggerItem>().useAbsorb = false;
                        col.GetComponent<TriggerItem>().StopAllCoroutines();
                    }

                    // 獲取物品並應用道具效果
                    col.GetComponent<TriggerItem>()
                        .ItemGet(CurrentAddMultiplyTime, CurrentAddMagnetTime, CurrentAddShieldTime);

                    // 如果是障礙物，重置敵人計數
                    if (col.GetComponent<TriggerItem>().typeItem == TriggerItem.TypeItem.Obstacle ||
                        col.GetComponent<TriggerItem>().typeItem == TriggerItem.TypeItem.Moving_Obstacle)
                    {
                        Debug.Log("[PlayerController] OnTriggerEnter: Obstacle hit, resetting enemy count");
                        if (EnemyController.instance)
                        {
                            EnemyController.instance.ResetCount();
                        }
                    }
                }

                // 檢測敵人碰撞
                if (col.GetComponent<EnemyController>())
                {
                    Debug.Log("[PlayerController] OnTriggerEnter: Collided with enemy");
                    if (col.GetComponent<EnemyController>().mesh)
                    {
                        ColActivate = false;
                        InitArrest(); // 初始化被捕獲狀態
                    }
                }
            }
        }
    }

    #endregion

    #region Unity Lifecycle Methods

    /// <summary>
    /// 初始化玩家控制器
    /// </summary>
    void Start()
    {
        // 設置角色狀態
        LoadData();

        ColActivate = true;
        
        if (ImmortalityEffect != null)
        {
            ImmortalityEffect.SetActive(false);
        }

        // 獲取組件引用
        characterController = this.GetComponent<CharacterController>();
        _roleAnimationManager = this.GetComponent<RoleAnimationManager>();
        speedMove = PlayerGameAttribute.gameAttribute.speed;

        jumpSecond = false;

        // 初始化磁鐵組件
        if (magnetCollider.GetComponent<TriggerMagnet>() != null)
        {
            magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet.gameObject.SetActive(false);
            magnetCollider.SetActive(false);
        }

        StopAllCoroutines();
        // 立即啟動而不是延遲啟動
        StartCoroutine(UpdateAction());
    }

    #endregion

    #region Reset and Restart Methods

    /// <summary>
    /// 重置玩家狀態和變量
    /// </summary>
    public void Reset()
    {
        Debug.Log("[PlayerController] Reset: Resetting player state and variables");
        ColActivate = false;

        UIManager.Instance.bestScorePanel.ResetPanel();
        // 重置動畫狀態
        _roleAnimationManager.m_Animator.SetFloat("IsMagnet", 0);
        _roleAnimationManager.m_Animator.SetBool("isSprint", false);
        _roleAnimationManager.m_Animator.SetBool("ForRocket", false);
        _roleAnimationManager.m_Animator.SetBool("IsCatch", false);

        // 禁用磁鐵效果
        if (magnetCollider.GetComponent<TriggerMagnet>() != null)
        {
            if (magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet != null)
            {
                magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet.SetActive(false);
            }
        }

        // 恢復重力
        if (gravity <= 0 && gravitysave > 0)
        {
            gravity = gravitysave;
        }

        // 重置各種狀態和變量
        positionStand = Position.Middle;
        timeJump = 0;
        IsArrest = false;
        jumpSecond = false;
        isDoubleJump = false;
        isMultiply = false;

        if (ControlSpecial)
        {
            ControlSpecial = false;
        }

        magnetCollider.SetActive(false);

        // 恢復跑步動畫
        _roleAnimationManager.isRum();

        // 重置位置
        if (GameController.Instance != null)
        {
            // 從死亡位置向前一點的位置復活，確保不會立即與障礙物碰撞
            Vector3 revivePosition = new Vector3(
                deathPosition.x,  // 保持相同的X坐標（跑道位置）
                GameController.Instance.posStart.y,  // 保持標準的Y坐標（高度）
                deathPosition.z + 2.0f  // 在死亡位置基礎上向前2個單位
            );
            transform.position = revivePosition;
            Debug.Log("[PlayerController] Reset: Player revived at position " + transform.position);
        }
        // 通知敵人重置位置
        if (EnemyController.instance != null)
        {
            EnemyController.instance.ReStart();
        }
        LoadData();
        StopAllCoroutines();
        StartCoroutine(UpdateAction());
    }

    /// <summary>
    /// 固定更新，確保玩家不會低於地面
    /// </summary>
    private void FixedUpdate()
    {
        if (transform.position.y < 0f)
        {
            transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
            Debug.Log("[PlayerController] FixedUpdate: Player position corrected to ground level");
        }
    }

    /// <summary>
    /// 每幀更新，處理無敵狀態和輸入檢測
    /// </summary>
    private void Update()
    {
        // 處理玩家停止後的繼續遊戲輸入
        if (StopPlayer)
        {
            // if (!UIManager.Instance.AutoRun)
            // {
            //     if (Input.GetKey(UIManager.Instance.KeyCodeContinueRun))
            //     {
            //         InitRunFirstTime();
            //     }
            //
            //     if (Input.GetMouseButtonDown(0))
            //     {
            //         InitRunFirstTime();
            //     }
            // }
        }

        // 處理無敵狀態
        if (IsImmortality)
        {
            if (_ImmortalityTime > 0)
            {
                _ImmortalityTime -= Time.deltaTime;
            }

            if (_ImmortalityTime <= 0)
            {
                IsImmortality = false;
                if (IsImmortalityAnimation)
                {
                    if (ImmortalityEffect != null)
                    {
                        ImmortalityEffect.SetActive(false);
                    }

                    IsImmortalityAnimation = false;
                }
            }
        }
    }

    #endregion

    #region Game Flow Methods

    /// <summary>
    /// 初始化首次運行
    /// </summary>
    void InitRunFirstTime()
    {
        Debug.Log("[PlayerController] InitRunFirstTime: Initializing first run");

        moveDir += this.transform.TransformDirection(Vector3.forward * speedMove);
        moveDir.y -= gravity * Time.deltaTime;
        CheckSideCollision();
        characterController.Move((moveDir + direction) * Time.deltaTime);
        if (PlayerGameAttribute.gameAttribute)
        {
            PlayerGameAttribute.gameAttribute.Pause(false);
        }

        _roleAnimationManager.PauseOff();
        if (GameController.Instance)
        {
            GameController.Instance.InstantiateEnemy();
        }

        StopPlayer = false;
        if (UIManager.Instance.ImgInfoToRun != null)
        {
            UIManager.Instance.ImgInfoToRun.SetActive(false);
        }
    }

    /// <summary>
    /// 主遊戲循環更新
    /// </summary>
    IEnumerator UpdateAction()
    {
        Debug.Log("[PlayerController] UpdateAction: Starting main game loop");
        while (PlayerGameAttribute.gameAttribute.life > 0)
        {
            if (PlayerGameAttribute.gameAttribute.pause == false && PlayerGameAttribute.gameAttribute.isPlaying &&
                UIManager.Instance)
            {
                GamepedInput(); // 手柄輸入檢測
                BitDo8Input(); // 搖杆輸入檢測
                KeyInput(); // 鍵盤輸入檢測
                DirectionAngleInput(); // 角度輸入檢測
                TouchDirectionAngleInput();
                CheckLane(); // 檢查跑道變更
                MoveForward(); // 向前移動
                //   Debug.Log($"[PlayerController] UpdateAction: MoveForward Position " + transform.position);
            }

            yield return 0;
        }

        Debug.Log($"[PlayerController] UpdateAction: Player died!!!  life  " + PlayerGameAttribute.gameAttribute.life);
        StartCoroutine(MoveBack()); // 後退一點
        Dead(); // 執行死亡邏輯
        yield return new WaitForSeconds(1);
        GameController.Instance.StartCoroutine(GameController.Instance.ResetGame()); // 重置遊戲
    }

    /// <summary>
    /// 死亡處理
    /// </summary>
    void Dead()
    {
        // 記錄死亡位置
        deathPosition = transform.position;
        Debug.Log("[PlayerController] Dead: Player died at position " + deathPosition);
        _roleAnimationManager.Dead();
    }

    /// <summary>
    /// 向後移動協程
    /// </summary>
    IEnumerator MoveBack()
    {
        float z = transform.position.z - 0.5f;
        bool complete = false;
        while (complete == false)
        {
            transform.position = Vector3.Lerp(transform.position,
                new Vector3(transform.position.x, transform.position.y, z), 2 * Time.deltaTime);
            if ((transform.position.z - z) < 0.05f)
            {
                complete = true;
            }

            yield return 0;
        }

        yield return 0;
    }

    /// <summary>
    /// 暫停動畫
    /// </summary>
    public void PauseOn()
    {
        Debug.Log("[PlayerController] PauseOn: Pausing player animation");
        _roleAnimationManager.PauseOn();
    }

    /// <summary>
    /// 恢復動畫
    /// </summary>
    public void PauseOff()
    {
        Debug.Log("[PlayerController] PauseOff: Resuming player animation");
        _roleAnimationManager.PauseOff();
    }

    #endregion

    #region Movement Methods

    /// <summary>
    /// 向前移動邏輯
    /// </summary>
    private void MoveForward()
    {
        speedMove = PlayerGameAttribute.gameAttribute.speed;

        // 地面檢測和跳躍處理
        if (characterController.isGrounded)
        {
            moveDir = Vector3.zero;
            if (directInput == DirectionInput.Up)
            {
                Jump();
                if (isDoubleJump)
                {
                    jumpSecond = true;
                }
            }
        }
        else
        {
            // 空中操作
            if (directInput == DirectionInput.Down)
            {
                QuickGround(); // 快速落地
            }

            if (directInput == DirectionInput.Up)
            {
                if (jumpSecond)
                {
                    JumpSeccond(); // 二段跳
                    jumpSecond = false;
                }
            }
        }

        moveDir.z = 0;

        // // 自動運行檢測
        // if (UIManager.Instance)
        // {
        //     if (!UIManager.Instance.AutoRun)
        //     {
        //         if (PlayerGameAttribute.gameAttribute)
        //         {
        //             PlayerGameAttribute.gameAttribute.Pause(true);
        //         }
        //
        //         _roleAnimationManager.PauseOn();
        //         StopPlayer = true;
        //         if (UIManager.Instance.ImgInfoToRun != null)
        //         {
        //             UIManager.Instance.ImgInfoToRun.SetActive(true);
        //         }
        //     }
        //     else
        //     {
                moveDir += this.transform.TransformDirection(Vector3.forward * speedMove);
        //     }
        // }

        // 應用重力和移動
        moveDir.y -= gravity * Time.deltaTime;
        CheckSideCollision();
        characterController.Move((moveDir + direction) * Time.deltaTime);
        directInput = DirectionInput.Null;
     //   Debug.Log($"[PlayerController] MoveForward: directInput ");
    }

    /// <summary>
    /// 檢查側面碰撞
    /// </summary>
    private void CheckSideCollision()
    {
        // 右側跑道碰撞檢測
        if (positionStand == Position.Right)
        {
            if ((int)characterController.collisionFlags == 5 ||
                characterController.collisionFlags == CollisionFlags.Sides)
            {
                if (transform.position.x < 1.75f && checkSideCollision == false)
                {
                    CameraFollow.instace.ActiveShake();
                    positionStand = Position.Middle;
                    checkSideCollision = true;
                //    Debug.Log(
                 //       "[PlayerController] CheckSideCollision: Collision detected on right side, moving to middle");
                }
            }
        }

        // 左側跑道碰撞檢測
        if (positionStand == Position.Left)
        {
            if ((int)characterController.collisionFlags == 5 ||
                characterController.collisionFlags == CollisionFlags.Sides)
            {
                if (transform.position.x > -1.75f && checkSideCollision == false)
                {
                    CameraFollow.instace.ActiveShake();
                    positionStand = Position.Middle;
                    checkSideCollision = true;
                 //   Debug.Log(
                 //       "[PlayerController] CheckSideCollision: Collision detected on left side, moving to middle");
                }
            }
        }

        // 中間跑道碰撞檢測
        if (positionStand == Position.Middle)
        {
            if ((int)characterController.collisionFlags == 5 ||
                characterController.collisionFlags == CollisionFlags.Sides)
            {
                if (transform.position.x < -0.05f && checkSideCollision == false)
                {
                    CameraFollow.instace.ActiveShake();
                    positionStand = Position.Left;
                    checkSideCollision = true;
                 //   Debug.Log("[PlayerController] CheckSideCollision: Collision detected, moving to left lane");
                }
                else if (transform.position.x > 0.05f && checkSideCollision == false)
                {
                    CameraFollow.instace.ActiveShake();
                    positionStand = Position.Right;
                    checkSideCollision = true;
                  //  Debug.Log("[PlayerController] CheckSideCollision: Collision detected, moving to right lane");
                }
            }
        }

        // 碰撞後延遲輸入處理
        if (checkSideCollision == true)
        {
            countDeleyInput += Time.deltaTime;
            if (countDeleyInput >= 1f)
            {
                checkSideCollision = false;
                countDeleyInput = 0;
            }
        }
    }

    /// <summary>
    /// 快速落地
    /// </summary>
    private void QuickGround()
    {
        moveDir.y -= jumpValue * 3;
        Debug.Log("[PlayerController] QuickGround: Applying quick ground force");
    }

    /// <summary>
    /// 復活處理
    /// </summary>
    public void Revive()
    {
        Debug.Log("[PlayerController] Revive: Reviving player");
        Reset();
        ActivateImmortality(); // 激活無敵狀態
    }

    /// <summary>
    /// 跳躍處理
    /// </summary>
    private void Jump()
    {
        SoundManager.Instance.PlayingSound("Jump");
        moveDir.y += jumpValue;
          Debug.Log($"[PlayerController] Jump: Jump value " + jumpValue);
            Debug.Log($"[PlayerController] Jump: moveDir.y " + moveDir.y);
    }

    /// <summary>
    /// 二段跳處理
    /// </summary>
    private void JumpSeccond()
    {
        moveDir.y += jumpValue * 1.2f;
        Debug.Log($"[PlayerController] JumpSeccond: Second jump value " + jumpValue);
        Debug.Log($"[PlayerController] JumpSeccond: moveDir.y " + moveDir.y);
    }

    /// <summary>
    /// 檢查跑道變更
    /// </summary>
    private void CheckLane()
    {
        // 中間跑道邏輯
        if (positionStand == Position.Middle)
        {
          //  Debug.Log($"[PlayerController] CheckLane: Current lane is middle");
            if (directInput == DirectionInput.Right)
            {
                positionStand = Position.Right;
                SoundManager.Instance.PlayingSound("Step"); // 播放腳步聲
            }
            else if (directInput == DirectionInput.Left)
            {
                positionStand = Position.Left;
                SoundManager.Instance.PlayingSound("Step"); // 播放腳步聲
            }
          //  Debug.Log($"[PlayerController] CheckLane: directInput " + directInput + "positionStand " + positionStand);
            // 平滑移動到中間位置
            if (transform.position.x > 0.1f)
            {
                direction = Vector3.Lerp(direction, Vector3.left * 6, Time.deltaTime * 500);
            }
            else if (transform.position.x < -0.1f)
            {
                direction = Vector3.Lerp(direction, Vector3.right * 6, Time.deltaTime * 500);
            }
            else
            {
                direction = Vector3.zero;
                checkSideCollision = false;
                transform.position = Vector3.Lerp(transform.position,
                    new Vector3(0, transform.position.y, transform.position.z), 6 * Time.deltaTime);
            }
        }
        // 左側跑道邏輯
        else if (positionStand == Position.Left)
        {
            if (directInput == DirectionInput.Right)
            {
                positionStand = Position.Middle;
                SoundManager.Instance.PlayingSound("Step"); // 播放腳步聲
           //     Debug.Log("[PlayerController] CheckLane: Moving from left to middle lane");
            }

            // 平滑移動到左側位置
            if (transform.position.x > -1.8f)
            {
                direction = Vector3.Lerp(direction, Vector3.left * 6, Time.deltaTime * 500);
            }
            else
            {
                direction = Vector3.zero;
                checkSideCollision = false;
                transform.position = Vector3.Lerp(transform.position,
                    new Vector3(-1.8f, transform.position.y, transform.position.z), 6 * Time.deltaTime);
            //    Debug.Log($"[PlayerController] CheckLane: Moved to left lane position " + transform.position);
            }
        }
        // 右側跑道邏輯
        else if (positionStand == Position.Right)
        {
            if (directInput == DirectionInput.Left)
            {
                positionStand = Position.Middle;
                SoundManager.Instance.PlayingSound("Step"); // 播放腳步聲
            //    Debug.Log("[PlayerController] CheckLane: Moving from right to middle lane");
            }

            // 平滑移動到右側位置
            if (transform.position.x < 1.8f)
            {
                direction = Vector3.Lerp(direction, Vector3.right * 6, Time.deltaTime * 500);
            }
            else
            {
                direction = Vector3.zero;
                checkSideCollision = false;
                transform.position = Vector3.Lerp(transform.position,
                    new Vector3(1.8f, transform.position.y, transform.position.z), 6 * Time.deltaTime);
             //   Debug.Log($"[PlayerController] CheckLane: Moved to right lane position " + transform.position);
            }
        }
        else
        {
            direction = Vector3.zero;
            checkSideCollision = false;
            transform.position = Vector3.Lerp(transform.position,
                new Vector3(1.8f, transform.position.y, transform.position.z), 6 * Time.deltaTime);
        }

        // 下滑處理
        if (directInput == DirectionInput.Down)
        {
            SoundManager.Instance.PlayingSound("Roll"); // 播放翻滾聲
         //   Debug.Log("[PlayerController] CheckLane: Rolling/sliding");
        }
    }

    #endregion

    #region Input Methods
    
    /// <summary>
    /// 鍵盤輸入檢測
    /// </summary>
    private void KeyInput()
    {
        if (Keyboard.current == null)
        {
            return;
        }
        if (Keyboard.current.anyKey.wasPressedThisFrame)
        {
            activeInput = true;
        }

        if (activeInput && checkSideCollision == false)
        {
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                directInput = DirectionInput.Left;
                activeInput = false;
            }
            else if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                directInput = DirectionInput.Right;
                activeInput = false;
            }
            else if (Keyboard.current.wKey.wasPressedThisFrame)
            {
                directInput = DirectionInput.Null;
                activeInput = false;
            }
            else if (Keyboard.current.sKey.wasPressedThisFrame)
            {
                directInput = DirectionInput.Null;
                activeInput = false;
            }
        }
    }
    
    /// <summary>
    /// 鍵盤輸入檢測
    /// </summary>
    private void BitDo8Input()
    {
        if (JoystickDeviceMgr.Instance == null)
        {
            return;
        }
        if (JoystickDeviceMgr.Instance.DownBtn || JoystickDeviceMgr.Instance.UpBtn || JoystickDeviceMgr.Instance.LeftBtn || JoystickDeviceMgr.Instance.RihgtBtn)
        {
            activeInput = true;
        }

        if (activeInput && checkSideCollision == false)
        {
            if (JoystickDeviceMgr.Instance.LeftBtn)
            {
                directInput = DirectionInput.Left;
                activeInput = false;
                JoystickDeviceMgr.Instance.LeftBtn = false;
            }
            else if (JoystickDeviceMgr.Instance.RihgtBtn)
            {
                directInput = DirectionInput.Right;
                activeInput = false;
                JoystickDeviceMgr.Instance.RihgtBtn = false;
            }
            else if (JoystickDeviceMgr.Instance.UpBtn)
            {
                directInput = DirectionInput.Null;
                activeInput = false;
                JoystickDeviceMgr.Instance.UpBtn = false;
            }
            else if (JoystickDeviceMgr.Instance.DownBtn)
            {
                directInput = DirectionInput.Null;
                JoystickDeviceMgr.Instance.DownBtn = false;
                activeInput = false;
            }
        }
    }
    
    private bool leftLast2, rightLast2, upLast2, downLast2;
    /// <summary>
    /// 摇杆輸入檢測
    /// </summary>
    private void GamepedInput()
    {
        if (Gamepad.current == null)
        {
            return;
        }

        // Debug.Log("[PlayerController] JoystickInput: Joystick curerent");
        Vector2 joystickValue = Gamepad.current.leftStick.ReadValue();
        if (checkSideCollision == false)
        {
        //    Debug.Log($"[PlayerController] JoystickInput: Joystick Value " + joystickValue);
            bool left = joystickValue.x <= -0.5f;
            bool right = joystickValue.x >= 0.5f;
            bool up = joystickValue.y >= 0.5f;
            bool down = joystickValue.y <= -0.5f;

            // 上升沿 = 这一帧真 && 上一帧假
            if (left && !leftLast2)
            {
                directInput = DirectionInput.Left;
            }

            else if (right && !rightLast2)
            {
                directInput = DirectionInput.Right;

            }
            else if (up && !upLast2)
            {
                directInput = DirectionInput.Null;


            }
            else if (down && !downLast2)
            {

                directInput = DirectionInput.Null;

            }

            // 存状态
            leftLast2 = left;
            rightLast2 = right;
            upLast2 = up;
            downLast2 = down;

        }
    }
    
    /// <summary>
    /// 角度輸入檢測（觸摸滑動）
    /// </summary>
    private void DirectionAngleInput()
    {
        if (Mouse.current == null)
        {
            return;
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            currentPos = Mouse.current.position.ReadValue();
            activeInput = true;
        }
    
        if (checkSideCollision == false)
        {
            if (activeInput)
            {
                float ang = CalculateAngle.GetAngle(currentPos, Mouse.current.position.ReadValue());
    
                // 根據滑動方向和角度判斷輸入方向
                if ((Mouse.current.position.ReadValue().x - currentPos.x) > 20)
                {
                    if (ang < 45 && ang > -45)
                    {
                        directInput = DirectionInput.Right;
                        activeInput = false;
              //          Debug.Log("[PlayerController] DirectionAngleInput: Swipe right detected");
                    }
                    else if (ang >= 45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
                   //     Debug.Log("[PlayerController] DirectionAngleInput: Swipe up-right detected");
                    }
                    else if (ang <= -45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
                 //       Debug.Log("[PlayerController] DirectionAngleInput: Swipe down-right detected");
                    }
                }
                else if ((Mouse.current.position.ReadValue().x - currentPos.x) < -20)
                {
                    if (ang < 45 && ang > -45)
                    {
                        directInput = DirectionInput.Left;
                        activeInput = false;
                //        Debug.Log("[PlayerController] DirectionAngleInput: Swipe left detected");
                    }
                    else if (ang >= 45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
               //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe down-left detected");
                    }
                    else if (ang <= -45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
               //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe up-left detected");
                    }
                }
                else if ((Mouse.current.position.ReadValue().y - currentPos.y) > 20)
                {
                    if ((Mouse.current.position.ReadValue().x - currentPos.x) > 0)
                    {
                        if (ang > 45 && ang <= 90)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                  //          Debug.Log("[PlayerController] DirectionAngleInput: Swipe up detected (right)");
                        }
                        else if (ang <= 45)
                        {
                            directInput = DirectionInput.Right;
                            activeInput = false;
                   //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe right detected (up)");
                        }
                    }
                    else if ((Mouse.current.position.ReadValue().x - currentPos.x) < 0)
                    {
                        if (ang < -45 && ang >= -89)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                   //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe up detected (left)");
                        }
                        else if (ang >= -45)
                        {
                            directInput = DirectionInput.Left;
                            activeInput = false;
                     //       Debug.Log("[PlayerController] DirectionAngleInput: Swipe left detected (up)");
                        }
                    }
                }
                else if ((Mouse.current.position.ReadValue().y - currentPos.y) < -20)
                {
                    if ((Mouse.current.position.ReadValue().x - currentPos.x) > 0)
                    {
                        if (ang > -89 && ang < -45)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                        //    Debug.Log("[PlayerController] DirectionAngleInput: Swipe down detected (right)");
                        }
                        else if (ang >= -45)
                        {
                            directInput = DirectionInput.Right;
                            activeInput = false;
                        //    Debug.Log("[PlayerController] DirectionAngleInput: Swipe right detected (down)");
                        }
                    }
                    else if ((Mouse.current.position.ReadValue().x - currentPos.x) < 0)
                    {
                        if (ang > 45 && ang < 89)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                       //     Debug.Log("[PlayerController] DirectionAngleInput: Swipe down detected (left)");
                        }
                        else if (ang <= 45)
                        {
                            directInput = DirectionInput.Left;
                            activeInput = false;
                       //     Debug.Log("[PlayerController] DirectionAngleInput: Swipe left detected (down)");
                        }
                    }
                }
            }
        }
    
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            // directInput = DirectionInput.Null;
            activeInput = false;
        }
    }

        /// <summary>
    /// 角度輸入檢測（觸摸滑動）
    /// </summary>
    private void TouchDirectionAngleInput()
    {
        if (Touchscreen.current == null)
        {
            return;
        }
        TouchControl tc = Touchscreen.current.touches[0];
        if (tc.press.wasPressedThisFrame)
        {
            currentPos = tc.startPosition.ReadValue();
            activeInput = true;
        }
    
        if (checkSideCollision == false)
        {
            if (activeInput)
            {
                float ang = CalculateAngle.GetAngle(currentPos, tc.position.ReadValue());
    
                // 根據滑動方向和角度判斷輸入方向
                if ((tc.position.ReadValue().x - currentPos.x) > 20)
                {
                    if (ang < 45 && ang > -45)
                    {
                        directInput = DirectionInput.Right;
                        activeInput = false;
              //          Debug.Log("[PlayerController] DirectionAngleInput: Swipe right detected");
                    }
                    else if (ang >= 45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
                   //     Debug.Log("[PlayerController] DirectionAngleInput: Swipe up-right detected");
                    }
                    else if (ang <= -45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
                 //       Debug.Log("[PlayerController] DirectionAngleInput: Swipe down-right detected");
                    }
                }
                else if ((tc.position.ReadValue().x - currentPos.x) < -20)
                {
                    if (ang < 45 && ang > -45)
                    {
                        directInput = DirectionInput.Left;
                        activeInput = false;
                //        Debug.Log("[PlayerController] DirectionAngleInput: Swipe left detected");
                    }
                    else if (ang >= 45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
               //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe down-left detected");
                    }
                    else if (ang <= -45)
                    {
                        directInput = DirectionInput.Null;
                        activeInput = false;
               //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe up-left detected");
                    }
                }
                else if ((tc.position.ReadValue().y - currentPos.y) > 20)
                {
                    if ((tc.position.ReadValue().x - currentPos.x) > 0)
                    {
                        if (ang > 45 && ang <= 90)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                  //          Debug.Log("[PlayerController] DirectionAngleInput: Swipe up detected (right)");
                        }
                        else if (ang <= 45)
                        {
                            directInput = DirectionInput.Right;
                            activeInput = false;
                   //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe right detected (up)");
                        }
                    }
                    else if ((tc.position.ReadValue().x - currentPos.x) < 0)
                    {
                        if (ang < -45 && ang >= -89)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                   //         Debug.Log("[PlayerController] DirectionAngleInput: Swipe up detected (left)");
                        }
                        else if (ang >= -45)
                        {
                            directInput = DirectionInput.Left;
                            activeInput = false;
                     //       Debug.Log("[PlayerController] DirectionAngleInput: Swipe left detected (up)");
                        }
                    }
                }
                else if ((tc.position.ReadValue().y - currentPos.y) < -20)
                {
                    if ((tc.position.ReadValue().x - currentPos.x) > 0)
                    {
                        if (ang > -89 && ang < -45)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                        //    Debug.Log("[PlayerController] DirectionAngleInput: Swipe down detected (right)");
                        }
                        else if (ang >= -45)
                        {
                            directInput = DirectionInput.Right;
                            activeInput = false;
                        //    Debug.Log("[PlayerController] DirectionAngleInput: Swipe right detected (down)");
                        }
                    }
                    else if ((tc.position.ReadValue().x - currentPos.x) < 0)
                    {
                        if (ang > 45 && ang < 89)
                        {
                            directInput = DirectionInput.Null;
                            activeInput = false;
                       //     Debug.Log("[PlayerController] DirectionAngleInput: Swipe down detected (left)");
                        }
                        else if (ang <= 45)
                        {
                            directInput = DirectionInput.Left;
                            activeInput = false;
                       //     Debug.Log("[PlayerController] DirectionAngleInput: Swipe left detected (down)");
                        }
                    }
                }
            }
        }
    
        if (tc.press.wasReleasedThisFrame)
        {
            // directInput = DirectionInput.Null;
            activeInput = false;
        }
    }
    #endregion

    #region Item Effect Methods

    /// <summary>
    /// 磁鐵道具效果
    /// </summary>
    public void Magnet(float time)
    {
        StopCoroutine("CancleMagnet");
        _roleAnimationManager.m_Animator.SetFloat("IsMagnet", 1f);
        magnetCollider.SetActive(true);
        if (magnetCollider.GetComponent<TriggerMagnet>() != null)
        {
            if (magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet != null)
            {
                magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet.SetActive(true);
            }
        }

        timeMagnet = time;
       // Debug.Log($"[PlayerController] Magnet: Magnet time added " + timeMagnet);
        StartCoroutine(CancleMagnet());
    }

    /// <summary>
    /// 激活無敵狀態
    /// </summary>
    public void ActivateImmortality()
    {
      //  Debug.Log("[PlayerController] ActivateImmortality: Activating immortality for " + ImmortalityTimeWhenRevived +
           //       " seconds");
        _ImmortalityTime = ImmortalityTimeWhenRevived;
        IsImmortality = true;
        if (!IsImmortalityAnimation)
        {
            IsImmortalityAnimation = true;
            if (ImmortalityEffect != null)
            {
                ImmortalityEffect.SetActive(true);
            }
        }
    }

    /// <summary>
    /// 道具無敵效果
    /// </summary>
    public void ItemImmortality(float time)
    {
        _ImmortalityTime = time;
        IsImmortality = true;
        if (!IsImmortalityAnimation)
        {
            IsImmortalityAnimation = true;
            if (ImmortalityEffect != null)
            {
                ImmortalityEffect.SetActive(true);
            }
        }
    }

    /// <summary>
    /// 取消磁鐵效果協程
    /// </summary>
    IEnumerator CancleMagnet()
    {
        while (timeMagnet > 0)
        {
            timeMagnet -= 1 * Time.deltaTime;
            yield return 0;
        }

        _roleAnimationManager.m_Animator.SetFloat("IsMagnet", 0);
        magnetCollider.SetActive(false);
        if (magnetCollider.GetComponent<TriggerMagnet>() != null)
        {
            if (magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet != null)
            {
                magnetCollider.GetComponent<TriggerMagnet>().ObjectMagnet.SetActive(false);
            }
        }

    }

    /// <summary>
    /// 二段跳道具效果
    /// </summary>
    public void JumpDouble(float time)
    {

        StopCoroutine("CancleJumpDouble");
        isDoubleJump = true;
        Debug.Log($"[PlayerController] JumpDouble: Double jump enabled");
        timeJump = time;
        StartCoroutine(CancleJumpDouble());
    }

    /// <summary>
    /// 取消二段跳效果協程
    /// </summary>
    IEnumerator CancleJumpDouble()
    {
        Debug.Log("[PlayerController] CancleJumpDouble: Starting double jump cancellation coroutine");
        while (timeJump > 0)
        {
            timeJump -= 1 * Time.deltaTime;
            yield return 0;
        }

        isDoubleJump = false;
        Debug.Log("[PlayerController] CancleJumpDouble: Double jump disabled");
    }

    /// <summary>
    /// 倍數道具效果
    /// </summary>
    public void Multiply(float time)
    {
        Debug.Log("[PlayerController] Multiply: Activating multiply effect for " + time + " seconds");
        StopCoroutine("CancleMultiply");
        isMultiply = true;
        timeMultiply = time;
        StartCoroutine(CancleMultiply());
    }

    /// <summary>
    /// 取消倍數效果協程
    /// </summary>
    IEnumerator CancleMultiply()
    {
        Debug.Log("[PlayerController] CancleMultiply: Starting multiply cancellation coroutine");
        while (timeMultiply > 0)
        {
            timeMultiply -= 1 * Time.deltaTime;
            yield return 0;
        }

        isMultiply = false;
    }

    /// <summary>
    /// 初始化被捕獲狀態
    /// </summary>
    public void InitArrest()
    {
        StopCoroutine("Arrest");
        UIManager.Instance.pauseInSpecial();
        StartCoroutine(Arrest());
    }

    IEnumerator Arrest()
    {
        IsArrest = true;
        if (EnemyController.instance)
        {
            EnemyController.instance.Arrest();
        }

        yield return new WaitForSeconds(0.5f);
    }

    #endregion
}