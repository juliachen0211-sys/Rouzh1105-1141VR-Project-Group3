using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Collections;
using Google.XR.Cardboard;
using TMPro;
using UnityEngine.SceneManagement;

/// <summary>
/// 用戶界面管理器
/// 管理遊戲中的所有UI元素，包括遊戲狀態界面、按鈕控制、分數顯示、設置面板等
/// </summary>
public class UIManager : SingletonMono<UIManager>
{
    /// <summary>
    /// GUI紋理組類
    /// 用於關聯UI紋理、文本和物品類型
    /// </summary>
    [System.Serializable]
    public class GroupGUITexture
    {
        public string name; // 名稱
        public TriggerItem.TypeItem itemType; // 關聯的物品類型
        public Image guiTexture; // UI紋理圖像
        public Text guiText; // UI文本
    }


    #region Public Fields

    [Header("UI元素設置")] public List<GroupGUITexture> itemStateSet = new List<GroupGUITexture>(); // 物品狀態UI集合

    public GameObject PauseGui; // 暫停界面
    public GameObject GameOverGui; // 遊戲結束界面
    public GameObject InGameGui; // 遊戲中界面
    public GameObject WinGameGui; // 獲勝界面
    public GameObject CoinTObj; // 金幣顯示對象
    public GameObject LifeTObj; // 生命值顯示對象
    public GameObject SettingsGUI; // 設置界面
    public GameObject BestScoreGUI; // 最高分界面

    public FloatingText FloatingText;
    [Header("文本顯示")] 
    public Text BestScoreText; // 最高分文本
    public Text PauseScore; // 暫停界面分數
    public Text PauseToWinScore; // 暫停界面獲勝所需分數
    public Text PauseBestScore; // 暫停界面最高分
    public Text GameOverScore; // 遊戲結束界面分數
    public Text GameToWinScore; // 遊戲結束界面獲勝所需分數
    public Text GameOverBestScore; // 遊戲結束界面最高分
    public Text TextCoinCollect; // 收集的金幣數文本
    public Text Textdistance; // 距離文本
    public Text LevelText; // 關卡文本
    public Text GameOverLevelText; // 遊戲結束界面關卡文本
    public Text WinLevelText; // 獲勝界面關卡文本
    public Text PauseLevelText; // 暫停界面關卡文本
    public Text WinScore; // 獲勝界面分數
    public Text WinDistance; // 獲勝界面距離
    public Text WinTextBestScore; // 獲勝界面最高分
    public Text CoinT; // 金幣總數文本
    public Text LifeT; // 生命值文本


    private string TextScore; // 分數文本前綴

    private string TextToWinInfo; // 獲勝信息文本前綴

    private string TextBestScore; // 最高分文本前綴

    [Header("按鈕和對象")] public GameObject ButtonToNewLevel; // 新關卡按鈕
    public Button ButtonRevival; // 復活按鈕
    public Image imageRevial;
    public Text textRevial;

    [Header("星級顯示對象")] public GameObject StartOFF1; // 關閉狀態星級1
    public GameObject StartON1; // 開啟狀態星級1
    public GameObject StartOFF2; // 關閉狀態星級2
    public GameObject StartON2; // 開啟狀態星級2
    public GameObject StartOFF3; // 關閉狀態星級3
    public GameObject StartON3; // 開啟狀態星級3
    public GameObject StartWinON1; // 獲勝界面開啟狀態星級1
    public GameObject StartWinON2; // 獲勝界面開啟狀態星級2
    public GameObject StartWinON3; // 獲勝界面開啟狀態星級3
    public GameObject StartWinOFF1; // 獲勝界面關閉狀態星級1
    public GameObject StartWinOFF2; // 獲勝界面關閉狀態星級2
    public GameObject StartWinOFF3; // 獲勝界面關閉狀態星級3

    public BestScorePanel bestScorePanel;

    public TextMeshProUGUI joyStickState;
    
    [Header("淡入淡出設置")] public GameObject PanelFade; // 淡入淡出面板
    [HideInInspector] public float TimeFade = 1; // 淡入淡出時間
    

    [Header("按鍵設置")] [HideInInspector] public KeyCode KeyCodeContinueRun = KeyCode.Space; // 繼續運行按鍵
    [HideInInspector] public KeyCode KeyCodeUP = KeyCode.W; // 上方向按鍵
    [HideInInspector] public KeyCode KeyCodeLeft = KeyCode.A; // 左方向按鍵
    [HideInInspector] public KeyCode KeyCodeRight = KeyCode.D; // 右方向按鍵
    [HideInInspector] public KeyCode KeyCodeDown = KeyCode.S; // 下方向按鍵

    [Header("信息顯示")] public GameObject ImgInfoToRun; // 運行信息圖像

    #endregion

    #region Private Fields

    private readonly string _appearTrigger = "Appear"; // 出現動畫觸發器
    private readonly string _disappearTrigger = "Disappear"; // 消失動畫觸發器

    int GetStart1; // 第一星級距離閾值
    int Getstart2; // 第二星級距離閾值
    int Getstart3; // 第三星級距離閾值

    #endregion

    private int initBestScore;

    /// <summary>
    /// 初始化UI管理器
    /// </summary>
    void Start()
    {
        TextScore = "距離\n"; // 分數文本前綴

        TextToWinInfo = "勝利距離\n"; // 獲勝信息文本前綴

        TextBestScore = "最高記錄\n"; // 最高分文本前綴
        // 設置畫布相機
        Canvas canvas = GetComponentInChildren<Canvas>().rootCanvas;
        canvas.worldCamera = Camera.main;
        initBestScore = GameData.LoadTotalBestScore();
        // 設置關卡文本
        if (LevelSystemManager.Instance)
        {
            int newlevel = (LevelSystemManager.Instance.CurrentLevel + 1);
            Debug.Log("[UIManager] Start: Level system found, current level: " + newlevel);
            if (LevelText != null)
            {
                LevelText.gameObject.SetActive(true);
                LevelText.text = "Level " + newlevel;
            }

            if (GameOverLevelText != null)
            {
                GameOverLevelText.gameObject.SetActive(true);
                GameOverLevelText.text = "Level " + newlevel;
            }

            if (PauseLevelText != null)
            {
                PauseLevelText.gameObject.SetActive(true);
                PauseLevelText.text = "Level " + newlevel;
            }

            if (WinLevelText != null)
            {
                WinLevelText.gameObject.SetActive(true);
                WinLevelText.text = "Level " + newlevel;
            }

            // 根據關卡數量決定是否顯示新關卡按鈕
            if (newlevel < LevelSystemManager.Instance.LevelSystenData.Count)
            {
                ButtonToNewLevel.SetActive(true);
                Debug.Log("[UIManager] Start: New level button enabled");
            }
            else
            {
                ButtonToNewLevel.SetActive(false);
                Debug.Log("[UIManager] Start: New level button disabled (last level)");
            }
        }
        else
        {
            // 如果沒有關卡系統，隱藏所有關卡相關UI
            ButtonToNewLevel.SetActive(false);
            if (LevelText != null)
            {
                LevelText.gameObject.SetActive(false);
            }

            if (GameOverLevelText != null)
            {
                GameOverLevelText.gameObject.SetActive(false);
            }

            if (PauseLevelText != null)
            {
                PauseLevelText.gameObject.SetActive(false);
            }

            if (WinLevelText != null)
            {
                WinLevelText.gameObject.SetActive(false);
            }
        }

        for (int i = 0; i < itemStateSet.Count; i++)
        {
            itemStateSet[i].guiTexture.transform.gameObject.SetActive(false);
            itemStateSet[i].guiText.transform.gameObject.SetActive(false);
        }

        // 初始化淡入淡出面板
        if (PanelFade != null)
        {
            PanelFade.GetComponent<Image>().enabled = false;
            PanelFade.SetActive(false);
        }

        // 初始化各種界面狀態
        InGameGui.SetActive(true);
        PauseGui.SetActive(false);
        GameOverGui.SetActive(false);
        WinGameGui.SetActive(false);
        CoinTObj.SetActive(true);
        LifeTObj.SetActive(true);
        SettingsGUI.SetActive(false);
        BestScoreGUI.SetActive(false);
        RestartStart();
    }

    private void OnEnable()
    {
        EventSystem.Subscribe(EventNames.JoyStickStateChange, JoyStcikStateChange);
        EventSystem.Subscribe(EventNames.ShowFloatingText,PlayFloatingText);
    }

    private void OnDisable()
    {
        EventSystem.Unsubscribe(EventNames.JoyStickStateChange, JoyStcikStateChange);
        EventSystem.Unsubscribe(EventNames.ShowFloatingText,PlayFloatingText);

    }

    #region Window Animation Methods

    /// <summary>
    /// 顯示窗口動畫
    /// </summary>
    /// <param name="window">要顯示的窗口對象</param>
    private void AppearWindow(GameObject window)
    {
        if (window == null)
        {
            Debug.LogWarning("[UIManager] AppearWindow: Window is null");
            return;
        }

        var anim = window.GetComponent<Animator>();

        if (anim == null)
        {
            Debug.LogWarning("[UIManager] AppearWindow: Window has no Animator component");
            return;
        }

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
            Debug.LogWarning("[UIManager] DisappearWindow: Window is null");
            return;
        }

        var anim = window.GetComponent<Animator>();

        if (anim == null)
        {
            Debug.LogWarning("[UIManager] DisappearWindow: Window has no Animator component");
            return;
        }

        anim.SetTrigger(_disappearTrigger);
        Debug.Log("[UIManager] DisappearWindow: Window disappeared with animation");
    }

    #endregion

    #region Unity Update Method
    
    private float time;
    /// <summary>
    /// 每幀更新UI狀態
    /// </summary>
    void Update()
    {
        time += Time.deltaTime;
        if (time < 0.1)
        {
            return;
        }

        time = 0;
        if (Application.isPlaying == false)
        {
            // 非播放模式不處理
        }
        else
        {
            // 處理星級顯示邏輯
            if ((int)PlayerGameAttribute.gameAttribute.distance > GetStart1)
            {
                if (!StartON1.activeSelf)
                {
                    StartON1.SetActive(true);
                    Debug.Log("[UIManager] Update: First star achieved");
                }
            }

            if ((int)PlayerGameAttribute.gameAttribute.distance > Getstart2)
            {
                if (!StartON2.activeSelf)
                {
                    StartON2.SetActive(true);
                    Debug.Log("[UIManager] Update: Second star achieved");
                }
            }

            if ((int)PlayerGameAttribute.gameAttribute.distance > Getstart3)
            {
                if (!StartON3.activeSelf)
                {
                    StartON3.SetActive(true);
                    Debug.Log("[UIManager] Update: Third star achieved");
                }

                // 達到第三星級時遊戲獲勝
                if (GameController.Instance && PlayerGameAttribute.gameAttribute)
                {
                    if (PlayerGameAttribute.gameAttribute.isPlaying)
                    {
                        Debug.Log("[UIManager] Update: Third star reached, game won");
                        PlayerGameAttribute.gameAttribute.isPlaying = false;

                        pauseInSpecial();

                        GameController.Instance.StartCoroutine(GameController.Instance.ResetGame());

                        PlayerController.Instance.GetComponent<Animator>().PlayInFixedTime("WinGameUI");
                        EnemyController.instance.GetComponent<Animator>().PlayInFixedTime("Idle");
                    }
                }
            }

            // 更新距離顯示文本
            if ((int)PlayerGameAttribute.gameAttribute.distance < GetStart1)
            {
                Textdistance.text = (int)PlayerGameAttribute.gameAttribute.distance + " / " +
                                    PlayerGameAttribute.gameAttribute.distanceToWin.ToString();
            }

            if (StartON1.activeSelf)
            {
                Textdistance.text = (int)PlayerGameAttribute.gameAttribute.distance + " / " + Getstart2.ToString();
            }

            if (StartON2.activeSelf)
            {
                Textdistance.text = (int)PlayerGameAttribute.gameAttribute.distance + " / " + Getstart3.ToString();
            }

            // 更新金幣和生命值顯示
            CoinT.text = PlayerGameAttribute.gameAttribute.Totalcoin.ToString();
            LifeT.text = PlayerGameAttribute.gameAttribute.lifeSave.ToString();
            TextCoinCollect.text = "" + PlayerGameAttribute.gameAttribute.coin;

            // 更新道具狀態UI
            if (PlayerController.Instance != null)
            {
                for (int i = 0; i < itemStateSet.Count; i++)
                {
                    // 跳躍道具狀態顯示
                    if (itemStateSet[i].itemType == TriggerItem.TypeItem.ItemJump)
                    {
                        if (PlayerController.Instance.timeJump > 0)
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(true);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(true);
                            ShowGUI(i, PlayerController.Instance.timeJump);
                        }
                        else
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(false);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(false);
                        }
                    }

                    // 磁鐵道具狀態顯示
                    if (itemStateSet[i].itemType == TriggerItem.TypeItem.ItemMagnet)
                    {
                        if (PlayerController.Instance.timeMagnet > 0)
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(true);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(true);
                            ShowGUI(i, PlayerController.Instance.timeMagnet);
                        }
                        else
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(false);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(false);
                        }
                    }

                    // 倍數道具狀態顯示
                    if (itemStateSet[i].itemType == TriggerItem.TypeItem.ItemMultiply)
                    {
                        if (PlayerController.Instance.timeMultiply > 0)
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(true);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(true);
                            ShowGUI(i, PlayerController.Instance.timeMultiply);
                        }
                        else
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(false);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(false);
                        }
                    }

                    // 護盾道具狀態顯示
                    if (itemStateSet[i].itemType == TriggerItem.TypeItem.ItemShield)
                    {
                        if (PlayerController.Instance._ImmortalityTime > 0)
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(true);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(true);
                            ShowGUI(i, PlayerController.Instance._ImmortalityTime);
                        }
                        else
                        {
                            itemStateSet[i].guiTexture.transform.gameObject.SetActive(false);
                            itemStateSet[i].guiText.transform.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }
        // X（关闭）被点
        if (Api.IsCloseButtonPressed)
        {
            Debug.Log("用户点了 关闭/X");
            // 一般这里直接退出 VR 场景
            Application.Quit();
        }
    }

    #endregion

    #region Start Management Methods

    /// <summary>
    /// 重啟星級系統
    /// </summary>
    void RestartStart()
    {
        // 隱藏所有星級顯示
        if (StartON1 != null)
        {
            StartON1.SetActive(false);
        }

        if (StartON2 != null)
        {
            StartON2.SetActive(false);
        }

        if (StartON3 != null)
        {
            StartON3.SetActive(false);
        }

        if (StartOFF1 != null)
        {
            StartOFF1.SetActive(false);
        }

        if (StartOFF2 != null)
        {
            StartOFF2.SetActive(false);
        }

        if (StartOFF3 != null)
        {
            StartOFF3.SetActive(false);
        }

        // 設置星級閾值
        GetStart1 = PlayerGameAttribute.gameAttribute.distanceToWin;
        Getstart2 = PlayerGameAttribute.gameAttribute.distanceToWin * 2;
        Getstart3 = PlayerGameAttribute.gameAttribute.distanceToWin * 3;
        Debug.Log("[UIManager] RestartStart: Star thresholds - 1st: " + GetStart1 + ", 2nd: " + Getstart2 + ", 3rd: " +
                  Getstart3);

        // 顯示關閉狀態的星級
        if (StartOFF1 != null)
        {
            StartOFF1.SetActive(true);
        }

        if (StartOFF2 != null)
        {
            StartOFF2.SetActive(true);
        }

        if (StartOFF3 != null)
        {
            StartOFF3.SetActive(true);
        }
    }

    #endregion

    #region Button Management Methods

    /// <summary>
    /// 退出遊戲，返回主菜單
    /// </summary>
    public void exit()
    {
        Debug.Log("[UIManager] exit: Exiting to main menu");
        SoundManager.Instance.PlayingSound("Button");
        SceneLoadManager.Instance.LoadScene(PlayerGameAttribute.gameAttribute.SceneTitleToload);
    }

    /// <summary>
    /// 暫停遊戲
    /// </summary>
    public void pause()
    {
        Debug.Log("[UIManager] pause: Pausing game");
        SoundManager.Instance.PlayingSound("Button");


        GameController.Instance.PlayerCam.GetComponent<Animator>().PlayInFixedTime("PauseUI");
        GameController.Instance.PlayerCam.GetComponent<Animator>().SetBool("IsUIManger", true);

        // 暫停遊戲邏輯
        if (PlayerGameAttribute.gameAttribute.life > 0 && PlayerGameAttribute.gameAttribute != null)
        {
            PlayerController.Instance.PauseOn();
            PlayerGameAttribute.gameAttribute.Pause(true);
            InGameGui.SetActive(false);
            GameOverGui.SetActive(false);
            WinGameGui.SetActive(false);
            PauseGui.SetActive(true);
            SettingsGUI.SetActive(false);
            AppearWindow(PauseGui);
            PauseScore.text = TextScore + (int)PlayerGameAttribute.gameAttribute.distance;

            PauseToWinScore.gameObject.SetActive(true);
            PauseToWinScore.text = TextToWinInfo + PlayerGameAttribute.gameAttribute.distanceToWin;

            PauseBestScore.text = TextBestScore + PlayerGameAttribute.gameAttribute.BestDistance;
        }
    }

    /// <summary>
    /// 特殊暫停（不顯示UI）
    /// </summary>
    public void pauseInSpecial()
    {
        Debug.Log("[UIManager] pauseInSpecial: Special pause triggered");
        if (PlayerGameAttribute.gameAttribute.life > 0 && PlayerGameAttribute.gameAttribute != null)
        {
            PlayerGameAttribute.gameAttribute.Pause(true);
        }
    }

    /// <summary>
    /// 特殊恢復（不隱藏UI）
    /// </summary>
    public void resumeInSpecial()
    {
        Debug.Log("[UIManager] resumeInSpecial: Special resume triggered");
        PlayerController.Instance.PauseOff();
        PlayerGameAttribute.gameAttribute.Pause(false);
    }

    /// <summary>
    /// 重新開始遊戲
    /// </summary>
    public void restart()
    {
        Debug.Log("[UIManager] restart: Restarting game");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");
        Fade_In();
        RestartStart();
        if (PlayerController.Instance)
        {
            PlayerController.Instance.ControlSpecial = true;
            PlayerController.Instance.PauseOn();
        }

        PauseGui.SetActive(false);
        DisappearWindow(PauseGui);
        SceneLoadManager.Instance.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// 恢復遊戲
    /// </summary>
    public void resume()
    {
        SoundManager.Instance.PlayingSound("Button");
        PlayerController.Instance.PauseOff();
        PlayerGameAttribute.gameAttribute.Pause(false);
        PauseGui.SetActive(false);
        DisappearWindow(PauseGui);
        GameOverGui.SetActive(false);
        WinGameGui.SetActive(false);
        InGameGui.SetActive(true);
        SettingsGUI.SetActive(false);
        AppearWindow(InGameGui);
    }

    /// <summary>
    /// 在總結界面退出遊戲
    /// </summary>
    public void sumExit()
    {
        Debug.Log("[UIManager] sumExit: Exiting from summary screen");
        SoundManager.Instance.PlayingSound("Button");
        SceneLoadManager.Instance.LoadScene(PlayerGameAttribute.gameAttribute.SceneTitleToload);
    }

    #endregion

    #region GUI Display Methods

    /// <summary>
    /// 顯示GUI元素
    /// </summary>
    /// <param name="i">GUI元素索引</param>
    /// <param name="time">顯示時間</param>
    private void ShowGUI(int i, float time)
    {
        if (itemStateSet[i].guiText != null)
        {
            itemStateSet[i].guiText.text = time.ToString("0") + "s";
        }
    }

    #endregion

    /// <summary>
    /// 關閉設置界面並保存更改
    /// </summary>
    /// <param name="Savechangue">是否保存更改</param>
    public void CloseSettingsAndSaveChangues()
    {
        SoundManager.Instance.PlayingSound("Button");

        SettingsGUI.SetActive(false);
        DisappearWindow(SettingsGUI);
        
    }
    
    #region Game Over and Win Methods

    /// <summary>
    /// 處理遊戲結束邏輯
    /// </summary>
    public void Gameover()
    {
        Debug.Log("[UIManager] Gameover: Handling game over logic");
        PlayerGameAttribute.gameAttribute.Pause(true);

        // 保存當前關卡的最佳距離
        if (LevelSystemManager.Instance != null)
        {
            int currentLevel = LevelSystemManager.Instance.CurrentLevel;
            PlayerGameAttribute.gameAttribute.SaveLevelBestDistance(currentLevel,
                (int)PlayerGameAttribute.gameAttribute.distance);
        }

        // 根據距離判斷是否獲勝
        if ((int)PlayerGameAttribute.gameAttribute.distance >= PlayerGameAttribute.gameAttribute.distanceToWin)
        {
            int BestScore = GameData.LoadTotalBestScore(); // 修改：使用累計最佳分數

            if (BestScore > initBestScore)
            {
                Debug.Log("[UIManager] Gameover: New best score achieved");
                GameData.SaveTotalBestScore((int)PlayerGameAttribute.gameAttribute.distance); // 修改：保存累計最佳分數
                WindowBestScore();
            }
            else
            {
                WinGame();
            }
        }
        else
        {
            NoWinGame();
        }
    }

    /// <summary>
    /// 顯示最高分窗口
    /// </summary>
    public void WindowBestScore()
    {
        InGameGui.SetActive(false);
        PauseGui.SetActive(false);
        WinGameGui.SetActive(false);
        GameOverGui.SetActive(false);
        SettingsGUI.SetActive(false);
        BestScoreGUI.SetActive(true);
        GameController.Instance.PlayerCam.GetComponent<Animator>().PlayInFixedTime("BestScoreUI");
        GameController.Instance.PlayerCam.GetComponent<Animator>().SetBool("IsUIManger", true);

        BestScoreText.text = TextBestScore + PlayerGameAttribute.gameAttribute.BestDistance.ToString(); // 修改：使用累計最佳分數
        AppearWindow(BestScoreGUI);
    }

    /// <summary>
    /// 關閉最高分窗口
    /// </summary>
    public void CloseWindowBestScore()
    {
        Debug.Log("[UIManager] CloseWindowBestScore: Closing best score window");
        DisappearWindow(BestScoreGUI);
        BestScoreGUI.SetActive(false);
        WinGame();
    }

    /// <summary>
    /// 處理遊戲獲勝邏輯
    /// </summary>
    public void WinGame()
    {
        Debug.Log("[UIManager] WinGame: Handling win game logic");
        // 保存獲得的金幣
        int NewScore = (int)PlayerGameAttribute.gameAttribute.Totalcoin + (int)PlayerGameAttribute.gameAttribute.coin;
        GameData.SaveCoin(NewScore);
        PlayerGameAttribute.gameAttribute.Totalcoin = GameData.LoadCoin();
        // 設置UI狀態
        InGameGui.SetActive(false);
        PauseGui.SetActive(false);
        GameOverGui.SetActive(false);
        WinGameGui.SetActive(true);
        SettingsGUI.SetActive(false);

        // 處理玩家死亡時的相機玩家動畫

        GameController.Instance.PlayerCam.GetComponent<Animator>().PlayInFixedTime("WinGameUI");
        GameController.Instance.PlayerCam.GetComponent<Animator>().SetBool("IsUIManger", true);

        // 處理星級顯示
        if ((int)PlayerGameAttribute.gameAttribute.distance > GetStart1)
        {
            if (!StartWinON1.activeSelf)
            {
                SoundManager.Instance.PlayingSound("GetItem");
                StartWinON1.SetActive(true);
            }

            StartWinOFF1.SetActive(true);
        }
        else
        {
            if (StartWinON1.activeSelf)
                StartWinON1.SetActive(false);
            StartWinOFF1.SetActive(false);
        }

        if ((int)PlayerGameAttribute.gameAttribute.distance > Getstart2)
        {
            if (!StartWinON2.activeSelf)
            {
                StartWinON2.SetActive(true);
            }

            StartWinOFF2.SetActive(true);
        }
        else
        {
            if (StartWinON2.activeSelf)
                StartWinON2.SetActive(false);
            StartWinOFF2.SetActive(false);
        }

        if ((int)PlayerGameAttribute.gameAttribute.distance > Getstart3)
        {
            if (!StartWinON3.activeSelf)
            {
                StartWinON3.SetActive(true);
            }

            StartWinOFF3.SetActive(true);
        }
        else
        {
            if (StartWinON3.activeSelf)
                StartWinON3.SetActive(false);
            StartWinOFF3.SetActive(false);
        }

        AppearWindow(WinGameGui);

        // 設置獲勝界面文本
        WinScore.text = "收集金幣\n" + PlayerGameAttribute.gameAttribute.coin.ToString();
        WinDistance.text = TextScore + (int)PlayerGameAttribute.gameAttribute.distance;
        WinTextBestScore.text =
            TextBestScore +
            (int)GameData.LoadLevelBestDistance(LevelSystemManager.Instance.CurrentLevel); // 修改：使用累計最佳分數


        // 處理關卡完成邏輯
        if ((int)PlayerGameAttribute.gameAttribute.distance > GetStart1 &&
            (int)PlayerGameAttribute.gameAttribute.distance < Getstart2)
        {
            if (LevelSystemManager.Instance)
            {
                LevelSystemManager.Instance.CompletedLevel(LevelSystemManager.Instance.CurrentLevel, 1);
            }
        }

        if ((int)PlayerGameAttribute.gameAttribute.distance > Getstart2 &&
            (int)PlayerGameAttribute.gameAttribute.distance < Getstart3)
        {
            if (LevelSystemManager.Instance)
            {
                LevelSystemManager.Instance.CompletedLevel(LevelSystemManager.Instance.CurrentLevel, 2);
            }
        }

        if ((int)PlayerGameAttribute.gameAttribute.distance > Getstart3)
        {
            if (LevelSystemManager.Instance)
            {
                LevelSystemManager.Instance.CompletedLevel(LevelSystemManager.Instance.CurrentLevel, 3);
            }
        }
    }

    /// <summary>
    /// 處理遊戲未獲勝邏輯
    /// </summary>
    public void NoWinGame()
    {
        // 設置UI狀態
        InGameGui.SetActive(false);
        PauseGui.SetActive(false);
        WinGameGui.SetActive(false);
        GameOverGui.SetActive(true);
        SettingsGUI.SetActive(false);
        AppearWindow(GameOverGui);

        // 處理玩家死亡時的相機玩家動畫

        GameController.Instance.PlayerCam.GetComponent<Animator>().PlayInFixedTime("GameOverUI");
        GameController.Instance.PlayerCam.GetComponent<Animator>().SetBool("IsUIManger", true);

        // 處理生命值邏輯
        if (PlayerGameAttribute.gameAttribute.lifeSave > 0)
        {
            int LifeT = (int)PlayerGameAttribute.gameAttribute.lifeSave - 1;
            GameData.SaveLife(LifeT);
            PlayerGameAttribute.gameAttribute.lifeSave = GameData.LoadLife();
        }

        // 設置復活按鈕狀態
        if (PlayerGameAttribute.gameAttribute.lifeSave >= 1)
        {
            ButtonRevival.interactable = true;
            Color c = imageRevial.color;
            c.a = 1;
            imageRevial.color = c;
            textRevial.color = c;
        }

        if (PlayerGameAttribute.gameAttribute.lifeSave <= 0)
        {
            ButtonRevival.interactable = false;
            Color c = imageRevial.color;
            c.a = 0.5f;
            imageRevial.color = c;
            textRevial.color = c;
        }

        // 設置遊戲結束界面文本
        GameOverScore.text = TextScore + (int)PlayerGameAttribute.gameAttribute.distance;
        GameToWinScore.gameObject.SetActive(true);
        GameToWinScore.text = TextToWinInfo + PlayerGameAttribute.gameAttribute.distanceToWin;
        GameOverBestScore.text =
            TextBestScore +
            GameData.LoadLevelBestDistance(LevelSystemManager.Instance.CurrentLevel); // 保持不變，因為BestDistance已更新為累計值
    }

    #endregion

    #region Settings Methods

    /// <summary>
    /// 打開設置界面
    /// </summary>
    public void OpenSettings()
    {
        Debug.Log("[UIManager] OpenSettings: Opening settings window");

        SoundManager.Instance.PlayingSound("Button");
        SettingsGUI.SetActive(true);
        AppearWindow(SettingsGUI);
    }

    #endregion

    #region Reward and Level Methods

    /// <summary>
    /// 重置UI狀態
    /// </summary>
    public void Reset()
    {
        Debug.Log("[UIManager] Reset: Resetting UI state");
        for (int i = 0; i < itemStateSet.Count; i++)
        {
            itemStateSet[i].guiTexture.transform.gameObject.SetActive(false);
            itemStateSet[i].guiText.transform.gameObject.SetActive(false);
        }
        CameraFollow.instace.Reset();
    }

    /// <summary>
    /// 進入新關卡
    /// </summary>
    public void NewLevel()
    {
        SoundManager.Instance.PlayingSound("Button");

        if (LevelSystemManager.Instance)
        {
            LevelSystemManager.Instance.LoadNewLevel();
        }
        else
        {
            Debug.LogError("[UIManager] NewLevel: Scene is not assigned to the Level");
        }
    }

    #endregion

    #region Revival Methods

    /// <summary>
    /// 使用金幣點擊復活按鈕
    /// </summary>
    public void ClickOnSaveMeButtonUsingCoin()
    {
        Debug.Log("[UIManager] ClickOnSaveMeButtonUsingCoin: Attempting revival using coin");
        if (PlayerGameAttribute.gameAttribute.lifeSave >= 1)
        {
            SoundManager.Instance.PlayingSound("Button");
            int LifeT = (int)PlayerGameAttribute.gameAttribute.lifeSave - 1;
            PlayerController.Instance.ControlSpecial = true;
            GameData.SaveLife(LifeT);
            Revival();
            PlayerGameAttribute.gameAttribute.lifeSave = GameData.LoadLife();
        }
    }

    /// <summary>
    /// 復活處理
    /// </summary>
    public void Revival()
    {
        Debug.Log("[UIManager] Revival: Handling revival");
        Fade_In();
        if (PlayerController.Instance)
        {
            PlayerController.Instance.PauseOn();
        }

        if (GameOverGui.activeInHierarchy)
        {
            DisappearWindow(GameOverGui);
            GameOverGui.SetActive(false);
        }

        SettingsGUI.SetActive(false);
        InGameGui.SetActive(true);
        AppearWindow(InGameGui);
        PlayerGameAttribute.gameAttribute.Revival();

        PlayerController.Instance.Revive();

        if (PlayerController.Instance)
        {
            PlayerController.Instance.PauseOff();
            Fade_Out();
        }
    }

    #endregion

    #region Fade Methods

    /// <summary>
    /// 淡入效果
    /// </summary>
    public void Fade_In()
    {
        Debug.Log("[UIManager] Fade_In: Starting fade in effect");
        PanelFade.SetActive(true);
        PanelFade.GetComponent<Image>().enabled = true;
        StartCoroutine(FadeIn());
    }

    /// <summary>
    /// 淡出效果
    /// </summary>
    public void Fade_Out()
    {
        Debug.Log("[UIManager] Fade_Out: Starting fade out effect");
        PanelFade.SetActive(true);
        PanelFade.GetComponent<Image>().enabled = true;
        StartCoroutine(FadeOut());
    }

    /// <summary>
    /// 淡入協程
    /// </summary>
    IEnumerator FadeIn()
    {
        Debug.Log("[UIManager] FadeIn: Fade in coroutine started");
        yield return new WaitForSeconds(TimeFade);
    }

    /// <summary>
    /// 淡出協程
    /// </summary>
    IEnumerator FadeOut()
    {
        Debug.Log("[UIManager] FadeOut: Fade out coroutine started");
        float i = 1;
        while (i >= 1)
        {
            PanelFade.GetComponent<Image>().color = new Color(255f, 255f, 255f, i);
            i -= 0.01f;
            yield return new WaitForSeconds(TimeFade);
        }

        PanelFade.GetComponent<Image>().enabled = false;
        PanelFade.SetActive(false);
        if (PlayerController.Instance)
        {
            PlayerController.Instance.ColActivate = true;
        }

        resumeInSpecial();
        if (EnemyController.instance)
        {
            EnemyController.instance.statusPlay = true;
            EnemyController.instance.ReStart();
        }

        Debug.Log("[UIManager] FadeOut: Fade out coroutine completed");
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
}