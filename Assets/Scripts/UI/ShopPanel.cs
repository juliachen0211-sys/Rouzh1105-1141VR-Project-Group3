using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;


public class ShopPanel : MonoBehaviour
{
    #region Public Fields
    [Header("角色选择")]
    public int selectPlayer;                    // 当前选择的玩家角色ID
    
    [Header("UI模板和容器")]
    public ListItemShop TempleteListItem;       // 列表项模板
    public Transform m_ContentHero;             // 英雄内容容器
    public Transform m_ContentItems;            // 物品内容容器
    public Scrollbar ScrollbarContentHero;      // 英雄滚动条
    public Scrollbar ScrollbarContentItems;     // 物品滚动条
    
    [Header("玩家预览")]
    public GameObject PlayerView;               // 玩家视图对象
    private GameObject PlayerCam;                // 玩家相机预览对象

    public Image ImageSelect;
    [Header("商店物品列表")]
    public List<ItemShop> ListItemShop;         // 商店物品列表
    #endregion
    
    /// <summary>
    /// 初始化商店面板
    /// </summary>
    void Start()
    {
        Init();
    }

    #region Initialization Methods
    /// <summary>
    /// 初始化商店面板
    /// </summary>
    void Init()
    {
        UpdateSelectCharacter();
        GenerateItems();
    }
    #endregion



    #region Character Selection Methods
    /// <summary>
    /// 更新选择的角色
    /// 从玩家偏好设置中加载当前选择的角色并更新预览
    /// </summary>
    public void UpdateSelectCharacter()
    {
        selectPlayer = PlayerPrefs.GetInt("SelectPlayer");
        ImageSelect.sprite = ListItemShop[selectPlayer].Image;
    }
    #endregion

    #region Item Generation Methods
    /// <summary>
    /// 生成商店物品列表
    /// 根据物品数据创建对应的UI列表项
    /// </summary>
    void GenerateItems()
    {
        // 遍历所有商店物品数据
        for (int i = 0; ListItemShop.Count > i; i++)
        {
            // 实例化列表项模板
            var item_go = Instantiate(TempleteListItem);

            // 处理虚拟货币类型的物品
            if (ListItemShop[i].ProductType == ItemShop.D3ProductType.VirtualMoney)
            {
                if (!item_go.gameObject.activeSelf)
                    item_go.gameObject.SetActive(true);
                    
                // 复制物品数据到列表项
                item_go.Item.TypeItem = ListItemShop[i].TypeItem;
                item_go.Item.Name = ListItemShop[i].Name;
                item_go.Item.ProductCode = ListItemShop[i].ProductCode;
                item_go.Item.ProductType = ListItemShop[i].ProductType;
                item_go.Item.ID = ListItemShop[i].ID;
                item_go.Item.Cant = ListItemShop[i].Cant;
                item_go.Item.Price = ListItemShop[i].Price;
                item_go.Item.Image = ListItemShop[i].Image;
                item_go.Item.Unlocked = ListItemShop[i].Unlocked;

                // 处理车辆类型物品
                if (ListItemShop[i].TypeItem == ItemShop.TypeItemShop.Car)
                {

                        item_go.ContentStatistics.SetActive(false);
          
                    // 设置父对象和缩放
                    item_go.gameObject.transform.SetParent(m_ContentHero);
                    item_go.transform.localScale = Vector3.one;
                    item_go.BuyCarCallBack = UpdateSelectCharacter;
                }

                // 处理生命值物品
                if (ListItemShop[i].TypeItem == ItemShop.TypeItemShop.Life)
                {
                    item_go.ContentStatistics.SetActive(false);
                    item_go.gameObject.transform.SetParent(m_ContentItems);
                    item_go.transform.localScale = Vector3.one;
                }
            }

            // 设置列表项位置
            item_go.transform.transform.localPosition = new Vector3(0f, 0f, 0f);
        }

        // 重置滚动条位置
        if (ScrollbarContentHero != null)
        {
            ScrollbarContentHero.value = 0f;
        }

        if (ScrollbarContentItems != null)
        {
            ScrollbarContentItems.value = 0f;
        }
    }
    #endregion
}
