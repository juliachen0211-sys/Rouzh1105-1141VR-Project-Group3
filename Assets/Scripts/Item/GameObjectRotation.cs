using UnityEngine;


    public class GameObjectRotation: MonoBehaviour
    {
        [Header("旋转速度")]
        public float rotationSpeed = 90f; // 度/秒
    
        [Header("旋转轴")]
        public Vector3 rotationAxis = Vector3.up; // 默认绕Y轴旋转
    
        [Header("旋转空间")]
        public Space space = Space.World; // 世界坐标或本地坐标
    
        void Update()
        {
            // 每帧旋转指定角度
            transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, space);
        }
    }
