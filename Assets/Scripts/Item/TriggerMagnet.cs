
using UnityEngine;

/// <summary>
/// 磁铁触发器类
/// 控制磁铁道具的视觉效果和金币吸收功能
/// </summary>
public class TriggerMagnet : MonoBehaviour 
{
    #region Public Fields
    /// <summary>
    /// 磁铁对象引用
    /// 用于显示磁铁效果和作为金币吸收的目标位置
    /// </summary>
    public GameObject ObjectMagnet;
    #endregion
    

    #region Collision Methods
    /// <summary>
    /// 触发器进入事件
    /// 检测到金币时启动吸收功能
    /// </summary>
    /// <param name="col">进入触发器的碰撞体</param>
    void OnTriggerEnter(Collider col)
    {
        // 检查碰撞对象是否为物品标签
        if (col.tag == "Item")
        {
            // 确保碰撞对象有TriggerItem组件
            if (col.GetComponent<TriggerItem>())
            {
                // 检查是否为金币类型
                if (col.GetComponent<TriggerItem>().typeItem == TriggerItem.TypeItem.Coin)
                {
                    // 根据是否有指定的磁铁对象来决定吸收目标
                    if (ObjectMagnet != null)
                    {
                        // 使用指定的磁铁对象作为吸收目标
                        col.GetComponent<TriggerItem>().StartCoroutine(
                            col.GetComponent<TriggerItem>().UseAbsorb(ObjectMagnet.gameObject));
                    }
                    else
                    {
                        // 使用当前对象作为吸收目标
                        col.GetComponent<TriggerItem>().StartCoroutine(
                            col.GetComponent<TriggerItem>().UseAbsorb(this.gameObject));
                    }
                }
            }
        }
    }
    #endregion
}
