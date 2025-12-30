
    using System;
    using UnityEngine;
    public class DontDestroyOnLoad:MonoBehaviour
    {
        static DontDestroyOnLoad _instance;

        void Awake()
        {
            if (_instance == null)          // 第一份
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);   // 关键：跨场景不销毁
            }
            else                            // 后来再加载的，一律销毁
            {
                Destroy(gameObject);
            }
        }
    }
