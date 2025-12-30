using System;
using System.Collections;
using System.Linq;
using Google.XR.Cardboard;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

/// <summary>
/// 菜單面板管理器
/// 管理遊戲主菜單的各種界面和功能，包括設置、商店、關卡系統等
/// </summary>
public class MenuPanel:MonoBehaviour
{
    #region Public Fields

    [Header("遊戲數據")][HideInInspector] public int coin; // 玩家金幣數量
    [HideInInspector] public int Life; // 玩家生命值
    public Text coinText; // 金幣顯示文本
    public Text LifeText; // 生命值顯示文本
    public Text BestScoreText; // 最高分顯示文本

    [Header("UI界面")] public GameObject TitleGUI; // 標題界面
    public GameObject TextObject; // 文本對象
    public GameObject SettingGUI; // 設置界面
    public GameObject ShopGui; // 商店界面
    public GameObject achieveGUI;
    public LevelSystem WindowLevelSystem; // 關卡系統窗口
    public GameObject SoundManagerObj;
    public GameObject LevelManagerObj;
    public FloatingText FloatingText;
    [Header("商店面板")] public ShopPanel _shopPanel; // 商店面板引用

    [Header("初始設置")][HideInInspector] public int lifeInitial = 5; // 初始生命值

    public TextMeshProUGUI joyStickState;
    
    
    private Joystick _joystick;
    private bool _isInitialized = false;
    
    private InputDevice _gamepad;
    private bool _isInitialized2 = false;
    #endregion

    #region Private Fields

    private readonly string _appearTrigger = "Appear"; // 出現動畫觸發器
    private readonly string _disappearTrigger = "Disappear"; // 消失動畫觸發器
    int FirstTime = 0; // 首次遊戲標識

    #endregion

    #region Public Fields

    public bool EnableRewardedWindow = true; // 是否啟用獎勵窗口

    #endregion

    private void Awake()
    {
        Instantiate(LevelManagerObj);
        Instantiate(SoundManagerObj);
    }

    /// <summary>
    /// 初始化菜單面板
    /// </summary>
    void Start()
    {
        lifeInitial = 5;
        Debug.Log("[MenuPanel] Start: Initializing menu panel");
        // 檢查是否首次遊戲
        FirstTime = PlayerPrefs.GetInt("FirstTime");
        Debug.Log("[MenuPanel] Start: First time play status = " + FirstTime);
        if (FirstTime == 1)
        {
            Life = GameData.LoadLife();
            Debug.Log("[MenuPanel] Start: Loaded existing life value = " + Life);
        }
        if (FirstTime == 0)
        {
            Life = lifeInitial;
            PlayerPrefs.SetInt("FirstTime", 1);
            GameData.SaveLife(Life);
            Debug.Log("[MenuPanel] Start: First time, set initial life value = " + Life);
        }
        // 更新UI文本顯示
        UpdateText(null);
        // 打開標題界面
        OpenTitle();
        Debug.Log("[MenuPanel] Start: Menu panel initialization completed");
        //  StartCoroutine(CheckJoyStick());

#if !UNITY_EDITOR
        Api.Recenter();
#endif
    }

    void OnEnable()
    {
        lifeInitial = 5;
        int life = GameData.LoadLife();
        int coin = GameData.LoadCoin();
        if (life == 0 && coin == 0)
        {
            Debug.Log($"重置 生命 " + lifeInitial);
            GameData.SaveLife(lifeInitial);
        }
        EventSystem.Subscribe(EventNames.JoyStickStateChange, JoyStcikStateChange);
        EventSystem.Subscribe(EventNames.UpdateMainUI, UpdateText);
        EventSystem.Subscribe(EventNames.ShowFloatingText,PlayFloatingText);
        EventSystem.Subscribe(EventNames.CloseLevelSystem,CloseLevelSystem);
    }

    private void OnDisable()
    {
        EventSystem.Unsubscribe(EventNames.JoyStickStateChange, JoyStcikStateChange);
        EventSystem.Unsubscribe(EventNames.UpdateMainUI, UpdateText);
        EventSystem.Unsubscribe(EventNames.ShowFloatingText,PlayFloatingText);
        EventSystem.Unsubscribe(EventNames.CloseLevelSystem,CloseLevelSystem);
    }

    



    private IEnumerator CheckJoyStick()
    {
    while (true)
    {
        // 获取所有已连接游戏控制器的名称
        // 获取所有已连接的输入设备
        var devices = InputSystem.devices;
        
        // 遍历所有设备
        foreach (var device in devices)
        {
            Debug.Log($"输入 设备名称 ："+ device.name +"---- Layout--- "+ device.layout + "+++  Type +++  " + device.GetType());
            // 检查设备是否是游戏控制器（Joystick 或 Gamepad）
            if (device is Joystick || device is Gamepad)
            {
                // 打印设备名称
                Debug.Log("已连接的游戏控制器: " + device.name);
            }
        }
        yield return new WaitForSeconds(5f);
    }
    }
    
    // private IEnumerator CheckJoyStick2()
    // {
    //
    //     while (true)
    //     {
    //         // 获取所有已连接游戏控制器的名称
    //         var joystickNames = Input.GetJoystickNames();
    //         Debug.Log("检测到控制器数量: " + joystickNames.Length);
    //
    //         for (int i = 0; i < joystickNames.Length; i++)
    //         {
    //             Debug.Log("控制器 " + i + ": " + joystickNames[i]);
    //         }
    //         foreach (var gp in Gamepad.all)
    //             Debug.Log($"手柄名称:{gp.displayName}  设备:{gp.device}  ID:{gp.deviceId}");
    //         // 每隔3秒检测一次
    //
    //         Debug.Log($"手柄 名字 222" + Gamepad.current);
    //         yield return new WaitForSeconds(5f);
    //     }
    // }
    #region UI Update Methods

    /// <summary>
    /// 更新UI文本顯示
    /// 從數據存儲中加載並更新所有文本顯示
    /// </summary>
    public void UpdateText(object obj)
    {
        Debug.Log("[MenuPanel] UpdateText: Updating UI text displays");
        coin = GameData.LoadCoin();
        Life = GameData.LoadLife();
        var levelBestDistances = GameData.LoadAllLevelBestDistances();
        int totalBestScore = 0;
        foreach (var kvp in levelBestDistances)
        {
            totalBestScore += kvp.Value;
        }
        BestScoreText.text = totalBestScore.ToString();
        LifeText.text = Life.ToString();
        coinText.text = coin.ToString();
        Debug.Log("[MenuPanel] UpdateText: Updated values - Coin: " + coin + ", Life: " + Life + ", BestScore: " +
                  totalBestScore);
    }

    #endregion

    #region Window Animation Methods

    /// <summary>
    /// 顯示窗口動畫
    /// </summary>
    /// <param name="window">要顯示的窗口對象</param>
    private void AppearWindow(GameObject window)
    {
        if (window == null)
        {
            Debug.LogWarning("[MenuPanel] AppearWindow: Window is null");
            return;
        }

        var anim = window.GetComponent<Animator>();

        if (anim == null)
        {
            Debug.LogWarning("[MenuPanel] AppearWindow: Window has no Animator component");
            return;
        }

        // 觸發出現動畫
        anim.SetTrigger(_appearTrigger);
    }

    /// <summary>
    /// 隱藏窗口動畫
    /// </summary>
    /// <param name="window">要隱藏的窗口對象</param>
    private void DisappearWindow(GameObject window)
    {
        if (window == null)
        {
            Debug.LogWarning("[MenuPanel] DisappearWindow: Window is null");
            return;
        }

        var anim = window.GetComponent<Animator>();

        if (anim == null)
        {
            Debug.LogWarning("[MenuPanel] DisappearWindow: Window has no Animator component");
            return;
        }

        // 觸發消失動畫
        anim.SetTrigger(_disappearTrigger);
    }

    #endregion

    #region Menu Navigation Methods

    /// <summary>
    /// 打開標題界面
    /// </summary>
    public void OpenTitle()
    {
        Debug.Log("[MenuPanel] OpenTitle: Opening title screen");
        SettingGUI.SetActive(false);
        ShopGui.SetActive(false);
        TextObject.SetActive(true);
        TitleGUI.SetActive(true);
        AppearWindow(TitleGUI);

        // 加載關卡系統數據
        if (LevelSystemManager.Instance)
        {
            LevelSystemManager.Instance.LoadDataFronMemory();
            Debug.Log("[MenuPanel] OpenTitle: Level system data loaded");
        }
    }

    private void CloseTiltle()
    {
        Debug.Log("[MenuPanel] CloseTitle: Closing title screen");
        DisappearWindow(TitleGUI);
        TitleGUI.SetActive(false);
        TextObject.SetActive(false);
    }

    public void OpenAchieve()
    {
        CloseTiltle();
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        SoundManager.Instance.loadVolumen();
        achieveGUI.SetActive(true);
        AppearWindow(achieveGUI);
    }

    /// <summary>
    /// 關閉設置界面
    /// </summary>
    public void CloseAchieve()
    {
        Debug.Log("[MenuPanel] CloseSettings: Closing settings window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");

        DisappearWindow(achieveGUI);
        achieveGUI.SetActive(false);
        OpenTitle();
    }

    /// <summary>
    /// 打開設置界面
    /// </summary>
    public void OpenSettings()
    {
        CloseTiltle();
        Debug.Log("[MenuPanel] OpenSettings: Opening settings window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        SoundManager.Instance.loadVolumen();
        SettingGUI.SetActive(true);
        AppearWindow(SettingGUI);
    }

    /// <summary>
    /// 關閉設置界面
    /// </summary>
    public void CloseSettings()
    {
        OpenTitle();
        Debug.Log("[MenuPanel] CloseSettings: Closing settings window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");

        DisappearWindow(SettingGUI);
        SettingGUI.SetActive(false);
    }

    /// <summary>
    /// 打開英雄窗口
    /// </summary>
    public void OpenHeroWindow()
    {
        Debug.Log("[MenuPanel] OpenHeroWindow: Opening hero window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        SoundManager.Instance.loadVolumen();
    }

    /// <summary>
    /// 關閉英雄窗口
    /// </summary>
    public void CloseHeroWindow()
    {
        Debug.Log("[MenuPanel] CloseHeroWindow: Closing hero window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
    }

    /// <summary>
    /// 打開無生命值窗口（商店）
    /// </summary>
    public void OpenNoLifeWindow()
    {
        CloseTiltle();
        Debug.Log("[MenuPanel] OpenNoLifeWindow: Opening no life window (shop)");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");

        ShopGui.SetActive(true);
        // 重置商店滾動條位置
        if (_shopPanel.ScrollbarContentHero != null)
        {
            _shopPanel.ScrollbarContentHero.value = 0f;
        }

        if (_shopPanel.ScrollbarContentItems != null)
        {
            _shopPanel.ScrollbarContentItems.value = 0f;
        }

        AppearWindow(ShopGui);
    }

    /// <summary>
    /// 關閉無生命值窗口
    /// </summary>
    public void CloseNoLifeWindow()
    {
        Debug.Log("[MenuPanel] CloseNoLifeWindow: Closing no life window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
    }

    #endregion

    #region Game Flow Methods

    /// <summary>
    /// 開始遊戲
    /// 根據玩家生命值決定是開始遊戲還是打開商店
    /// </summary>
    public void StartGame()
    {
        Debug.Log("[MenuPanel] StartGame: Starting game, current life = " + Life);
        if (Life > 0)
        {
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayingSound("Button");
            TitleGUI.SetActive(false);
            TextObject.SetActive(false);
            DisappearWindow(TitleGUI);

            // 如果有關卡系統，則打開關卡選擇窗口
            if (LevelSystemManager.Instance)
            {
                OpenLevelSystemWindow();
            }
        }

        if (Life <= 0)
        {
            Debug.Log("[MenuPanel] StartGame: No life remaining, opening shop");
            OpenNoLifeWindow();
        }
    }

    /// <summary>
    /// 打開商店場景
    /// </summary>
    public void ShopSceneOpen()
    {
        CloseTiltle();
        Debug.Log("[MenuPanel] ShopSceneOpen: Opening shop scene");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        ShopGui.SetActive(true);
        // 重置商店滾動條位置
        if (_shopPanel.ScrollbarContentHero != null)
        {
            _shopPanel.ScrollbarContentHero.value = 0f;
        }

        if (_shopPanel.ScrollbarContentItems != null)
        {
            _shopPanel.ScrollbarContentItems.value = 0f;
        }

        AppearWindow(ShopGui);
    }

    /// <summary>
    /// 關閉商店場景
    /// </summary>
    public void ShopSceneClose()
    {
        Debug.Log("[MenuPanel] ShopSceneClose: Closing shop scene");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        // 重置商店滾動條位置
        if (_shopPanel.ScrollbarContentHero != null)
        {
            _shopPanel.ScrollbarContentHero.value = 0f;
        }

        if (_shopPanel.ScrollbarContentItems != null)
        {
            _shopPanel.ScrollbarContentItems.value = 0f;
        }

        DisappearWindow(ShopGui);
        ShopGui.SetActive(false);
        OpenTitle();
    }

    /// <summary>
    /// 打開關卡系統窗口
    /// </summary>
    public void OpenLevelSystemWindow()
    {
        Debug.Log("[MenuPanel] OpenLevelSystemWindow: Opening level system window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        ShopGui.SetActive(false);
        WindowLevelSystem.gameObject.SetActive(true);
        AppearWindow(WindowLevelSystem.gameObject);
        CloseTiltle();
    }

    /// <summary>
    /// 關閉關卡系統窗口
    /// </summary>
    public void CloseLevelSystemWindow()
    {
        Debug.Log("[MenuPanel] CloseLevelSystemWindow: Closing level system window");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        DisappearWindow(WindowLevelSystem.gameObject);
        WindowLevelSystem.gameObject.SetActive(false);
        OpenTitle();
    }

    private void Update()
    {
        // X（关闭）被点
        if (Api.IsCloseButtonPressed)
        {
            Debug.Log("用户点了 关闭/X");
            Application.Quit();
        }

        // // 每帧检查手柄连接状态
        // if (!_isInitialized2)
        // {
        //     CheckGamepadConnection2();
        //     return;
        // }
        //
        // // 检测所有主要按钮
        // CheckButtons2();
    }

    #endregion

    private void JoyStcikStateChange(object obj)
    {
        if (obj == null)
        {
            return;
        }
        Tuple<bool> data = obj as Tuple<bool>;
        if (data == null)
        {
            return;
        }
        joyStickState.gameObject.SetActive(data.Item1);
        
    }

    private void PlayFloatingText(object obj)
    {
        if (obj == null)
        {
            return;
        }
        FloatingTextData data = obj as FloatingTextData;
        if (data == null)
        {
            return;
        }
        FloatingText.Play(data.Name, data.color);
    }

    private void CloseLevelSystem(object obj)
    {
        CloseLevelSystemWindow();
    }
    
    // private void CheckGamepadConnection2()
    // {
    //     // 1. 每帧重新抓设备（热插拔友好）
    //     _gamepad = InputSystem.devices
    //         .FirstOrDefault(d => d.layout == "AndroidGamepadWithDpadAxes");
    //     
    //     if (_gamepad != null)
    //     {
    //      //   foreach (var item in Gamepad.all)
    //         {
    //             Debug.Log("_gamepad 手柄已连接: " + _gamepad.name);
    //         }
    //         _isInitialized2 = true;
    //     }
    //     else
    //     {
    //         Debug.Log("未检测到游戏手柄，请确保已切换到Android模式");
    //     }
    // }

    // private void CheckButtons2()
    // {
    //     foreach (var control in _gamepad.allControls)
    //     {
    //       //  Debug.Log($"gamepad AllControls name : {control.name}");
    //         if (control is ButtonControl button2)
    //         {
    //            // Debug.Log($"button2  name "+ control.name + "button2 path" + control.path + " button2 value" + button2.value);
    //             
    //             if(button2.isPressed)
    //             {
    //                 Debug.Log($"_gamepad.isPressed按钮按下: {control.displayName} | 路径: {control.path}");
    //             }
    //
    //             if (button2.wasPressedThisFrame)
    //             {
    //                 Debug.Log($"_gamepad.wasPressedThisFrame 按钮按下: {control.displayName} | 路径: {control.path}");
    //                 
    //             }
    //             
    //         }
    //     }
    // }
}