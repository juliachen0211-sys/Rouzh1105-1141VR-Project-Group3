using System;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;

/// <summary>
/// 商店物品列表項類
/// 管理商店中單個物品的顯示、購買和選擇邏輯
/// </summary>
public class ListItemShop : MonoBehaviour
{
    #region Public Fields

    [Header("UI組件")] public Image Image; // 物品圖像
    public Text NameText; // 物品名稱文本
    public Text PriceText; // 價格文本
    public Button Button; // 操作按鈕
    public Sprite ImageButtonBuy; // 購買按鈕圖像
    public Sprite ImageButtonSelect; // 選擇按鈕圖像
    public Text ButtonText; // 按鈕文本
    public Image ImageIconCoin; // 金幣圖標
    public Sprite ImageIconVirtualCoin; // 虛擬金幣圖標

    [Header("統計信息面板")] public GameObject ContentStatistics; // 統計信息內容對象
    public Slider ScrollbarAddMultiplyTime; // 增加倍數時間滑塊
    public TextMeshProUGUI TextAddMultiplyTime; // 增加倍數時間文本
    public Slider ScrollbarAddMagnetTime; // 增加磁鐵時間滑塊
    public TextMeshProUGUI TextAddMagnetTime; // 增加磁鐵時間文本
    public Slider ScrollbarAddShieldTime; // 增加護盾時間滑塊
    public TextMeshProUGUI TextAddShieldTime; // 增加護盾時間文本

    #endregion

    #region Hidden Public Fields

    [HideInInspector] public ItemShop Item; // 關聯的物品數據
    [HideInInspector] public string BuyText = "購買"; // 購買文本
    [HideInInspector] public string NOCoinText = "金幣不足"; // 金幣不足文本
    [HideInInspector] public string SelectText = "選擇"; // 選擇文本
    [HideInInspector] public string InUseText = "使用中"; // 使用中文本

    #endregion

    #region Events

    /// <summary>
    /// 購買車輛回調事件
    /// </summary>
    public Action BuyCarCallBack;
    
    
    #endregion

    #region Unity Lifecycle Methods

    /// <summary>
    /// 初始化列表項
    /// </summary>
    void Start()
    {
        BuyText = "購買";
        NOCoinText = "金幣不足";
        SelectText = "選擇";
        InUseText = "使用中";
        // 設置物品圖像
        Image.sprite = Item.Image;
        Image.SetNativeSize();
        // 根據物品類型設置名稱顯示
        if (Item.TypeItem == ItemShop.TypeItemShop.Life)
        {
            NameText.text = Item.Name + " * " + Item.Cant.ToString();
            Debug.Log("[ListItemShop] Start: Life item initialized - " + Item.Name + " *" + Item.Cant);
        }
        else
        {
            NameText.text = Item.Name;
        }

        // 設置價格顯示
        PriceText.text = Item.Price.ToString();
        Debug.Log("[ListItemShop] Start: Item price set to " + Item.Price);

        // 從玩家偏好設置中加載物品解鎖狀態
        if (Item.ID == 0)
        {
            Item.Unlocked = 1;
        }
        else
        {
            Item.Unlocked = PlayerPrefs.GetInt(Item.Name + Item.ID);
        }

        // 添加按鈕點擊監聽器
        Button.onClick.AddListener(BuyOrSelectItem);

        // 設置金幣圖標
        ImageIconCoin.sprite = ImageIconVirtualCoin;
    }

    float time = 0;

    /// <summary>
    /// 每幀更新UI狀態
    /// </summary>
    void Update()
    {
        time += Time.deltaTime;
        if (time < 1f)
        {
            return;
        }

        time = 0f;
        // 生命值物品的UI更新邏輯
        if (Item.TypeItem == ItemShop.TypeItemShop.Life)
        {
            if (Item.ProductType == ItemShop.D3ProductType.VirtualMoney)
            {
                int playCoin = GameData.LoadCoin();
                // 檢查玩家是否有足夠金幣購買
                if (playCoin >= Item.Price)
                {
                    if (Button.image.sprite != ImageButtonBuy)
                    {
                        Button.image.sprite = ImageButtonBuy;
                    }

                    Button.interactable = true;
                    ButtonText.text = BuyText;
                }

                if (playCoin < Item.Price)
                {
                    if (Button.image.sprite != ImageButtonBuy)
                    {
                        Button.image.sprite = ImageButtonBuy;
                    }

                    Button.interactable = false;
                    ButtonText.text = NOCoinText;
                    // Debug.Log("[ListItemShop] Update: Not enough coins for life item - need " + Item.Price + ", have " + MenuPanel.Instance.coin);
                }
            }
            else
            {
                // 非虛擬貨幣物品始終可購買
                if (Button.image.sprite != ImageButtonBuy)
                {
                    Button.image.sprite = ImageButtonBuy;
                }

                Button.interactable = true;
                ButtonText.text = BuyText;
            }
        }

        // 車輛或無類型物品的UI更新邏輯
        if (Item.TypeItem == ItemShop.TypeItemShop.Car || Item.TypeItem == ItemShop.TypeItemShop.None)
        {
            // 未解鎖物品的UI狀態
            if (Item.Unlocked == 0)
            {
                if (Item.ProductType == ItemShop.D3ProductType.VirtualMoney)
                {                
                    int playCoin = GameData.LoadCoin();
                    // 檢查玩家是否有足夠金幣購買
                    if (playCoin >= Item.Price)
                    {
                        if (Button.image.sprite != ImageButtonBuy)
                        {
                            Button.image.sprite = ImageButtonBuy;
                        }

                        Button.interactable = true;
                        ButtonText.text = BuyText;
                    }

                    if (playCoin < Item.Price)
                    {
                        if (Button.image.sprite != ImageButtonBuy)
                        {
                            Button.image.sprite = ImageButtonBuy;
                        }

                        Button.interactable = false;
                        ButtonText.text = NOCoinText;
                        // Debug.Log("[ListItemShop] Update: Not enough coins for car item - need " + Item.Price + ", have " + MenuPanel.Instance.coin);
                    }
                }
            }

            // 已解鎖物品的UI狀態
            if (Item.Unlocked == 1)
            {
                if (Item.ProductType == ItemShop.D3ProductType.VirtualMoney)
                {
                    int selectPlayer = PlayerPrefs.GetInt("SelectPlayer");

                    // 檢查是否為當前選擇的角色
                    if (selectPlayer == Item.ID)
                    {
                        if (Button.image.sprite != ImageButtonSelect)
                        {
                            Button.image.sprite = ImageButtonSelect;
                        }

                        Button.interactable = false;
                        ButtonText.text = InUseText;
                        // Debug.Log("[ListItemShop] Update: Car item in use - " + Item.Name);
                    }

                    if (selectPlayer != Item.ID)
                    {
                        if (Button.image.sprite != ImageButtonSelect)
                        {
                            Button.image.sprite = ImageButtonSelect;
                        }

                        Button.interactable = true;
                        ButtonText.text = SelectText;
                        // Debug.Log("[ListItemShop] Update: Car item available for selection - " + Item.Name);
                    }
                }
            }
        }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// 購買或選擇物品
    /// 根據物品狀態執行相應的操作
    /// </summary>
    public void BuyOrSelectItem()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayingSound("Button");

        // 生命值物品購買邏輯
        if (Item.TypeItem == ItemShop.TypeItemShop.Life)
        {
            int playCoin = GameData.LoadCoin();
            Debug.Log("[ListItemShop] BuyOrSelectItem: Processing life item purchase");
            if (playCoin >= Item.Price)
            {
                Debug.Log("[ListItemShop] BuyOrSelectItem: Sufficient coins, processing purchase");
                // 扣除金幣並增加生命值
                int Coinsave = PlayerPrefs.GetInt("Coin") - (int)Item.Price;
                GameData.SaveCoin(Coinsave);
                Debug.Log("[ListItemShop] BuyOrSelectItem: Coin deducted, new balance: " + Coinsave);

                int lifesave = PlayerPrefs.GetInt("Life") + Item.Cant;
                GameData.SaveLife(lifesave);
                Debug.Log("[ListItemShop] BuyOrSelectItem: Life added, new life count: " + lifesave);
                EventSystem.Trigger(EventNames.UpdateMainUI, null);
                EventSystem.Trigger(EventNames.ShowFloatingText, new FloatingTextData("恭喜！購買成功",0, Color.green));

            }
            else
            {
                Debug.Log("[ListItemShop] BuyOrSelectItem: Insufficient coins for life item purchase - need " +
                          Item.Price + ", have " + playCoin);
            }
        }

        // 車輛物品購買和選擇邏輯
        if (Item.TypeItem == ItemShop.TypeItemShop.Car)
        {
            // 未解鎖時的購買邏輯
            if (Item.Unlocked == 0)
            {
            int playCoin = GameData.LoadCoin();
                
                if (playCoin >= Item.Price)
                {
                    // 解鎖物品並保存狀態
                    Item.Unlocked = 1;
                    PlayerPrefs.SetInt(Item.Name + Item.ID, 1);
                    Item.Unlocked = PlayerPrefs.GetInt(Item.Name + Item.ID);
                    // 扣除金幣
                    int Coinsave = PlayerPrefs.GetInt("Coin") - (int)Item.Price;
                    GameData.SaveCoin(Coinsave);
                    EventSystem.Trigger(EventNames.UpdateMainUI, null);
                    EventSystem.Trigger(EventNames.ShowFloatingText, new FloatingTextData("恭喜！購買成功",0, Color.green));

                }
                else
                {
                    Debug.Log("[ListItemShop] BuyOrSelectItem: Insufficient coins for car item purchase - need " +
                              Item.Price + ", have " +playCoin);
                }
            }

            // 已解鎖時的選擇邏輯
            if (Item.Unlocked == 1)
            {
                int selectPlayer = PlayerPrefs.GetInt("SelectPlayer");
                if (selectPlayer != Item.ID)
                {
                    Debug.Log("[ListItemShop] BuyOrSelectItem: Selecting new player character - " + Item.Name);
                    // 設置為當前選擇的角色
                    PlayerPrefs.SetInt("SelectPlayer", Item.ID);
    
                    EventSystem.Trigger(EventNames.ShowFloatingText, new FloatingTextData("更換車輛成功", 0,Color.green));
                    
                    if (BuyCarCallBack != null)
                    {
                        BuyCarCallBack.Invoke();
                        Debug.Log("[ListItemShop] BuyOrSelectItem: BuyCarCallBack invoked");
                    }
                }
                else
                {
                    Debug.Log("[ListItemShop] BuyOrSelectItem: Player character already selected - " + Item.Name);
                }
            }
        }
    }

    #endregion
}