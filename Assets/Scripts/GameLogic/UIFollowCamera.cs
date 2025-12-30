using UnityEngine;

public class UIFollowCamera : MonoBehaviour
{

    public Transform leader;   

    public float zOffset = -10f; 
    public float yOffset = 7f;
    // void LateUpdate()
    // {
    //     if (leader == null) return;
    //
    //     Vector3 me = transform.position;   // 自己的当前坐标
    //     me.z = leader.position.z - zOffset;// 只改 z
    //     me.x = 0;
    //     me.y = leader.position.y + 7f;
    //     transform.position = me;           // 写回去
    // }
    
    public float smoothSpeed = 10f; // 添加平滑移动
    
    private Vector3 targetPosition;
    
    void LateUpdate()
    {
        if (leader == null) return;
        
        // 计算目标位置
        targetPosition = new Vector3(
            0f,
            leader.position.y + yOffset,
            leader.position.z - zOffset
        );
        
        // 使用插值平滑移动
        transform.position = Vector3.Lerp(
            transform.position, 
            targetPosition, 
            Time.deltaTime * smoothSpeed
        );
    }
}

