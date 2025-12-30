using UnityEngine;

public class CoinRotation : MonoBehaviour 
{
    /// <summary>
    /// 触发器碰撞事件处理
    /// 当对象进入触发器范围时调用
    /// </summary>
    /// <param name="col">碰撞到的触发器Collider组件</param>
    void OnTriggerEnter(Collider col)
    {
        // 检查碰撞对象是否为物品标签
        if (col.tag == "Item")
        {
            // 确保碰撞对象有TriggerItem组件
            if (col.GetComponent<TriggerItem>())
            {
                // 检查是否有物品旋转组件，如果有则播放金币动画
                if (col.GetComponent<TriggerItem>().itemRotate != null)
                {
                    col.GetComponent<TriggerItem>().itemRotate.PlayCoin();
                }

                // 检查是否为移动障碍物，如果是则启用移动功能
                if (col.GetComponent<TriggerItem>().typeItem == TriggerItem.TypeItem.Moving_Obstacle)
                {
                    col.GetComponent<TriggerItem>().UseMovingItem();
                }
            }
        }
    }
}