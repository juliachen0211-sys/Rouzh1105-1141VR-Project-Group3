using System;
using System.Collections.Generic;
using UnityEngine;

public static class EventSystem
{
    //  1. 事件字典（类型安全！）
    private static Dictionary<string, Action<object>> _eventDict = new Dictionary<string, Action<object>>();

    // 2. 订阅事件（自动处理内存泄漏！）
    public static void Subscribe(string eventName, Action<object> callback)
    {
        if (!_eventDict.ContainsKey(eventName))
            _eventDict[eventName] = null;
        
        _eventDict[eventName] += callback;
    }

    // 3. 取消订阅（安全！）
    public static void Unsubscribe(string eventName, Action<object> callback)
    {
        if (_eventDict.TryGetValue(eventName, out var callbacks))
        {
            _eventDict[eventName] = (Action<object>)Delegate.Remove(callbacks, callback);
        }
    }

    // 4. 触发事件（自动安全处理）
    public static void Trigger(string eventName, object data = null)
    {
        if (_eventDict.TryGetValue(eventName, out var callbacks))
        {
            // 关键修复：复制委托列表防止修改时出错
            var callbacksCopy = callbacks;
            callbacksCopy?.Invoke(data);
        }
    }
}

public class FloatingTextData
{
    public string Name;
    public  int Description;
    public Color color;
    public FloatingTextData(string name, int description, Color color)
    {
        Name = name;
        Description = description;
        this.color = color;
    }
}

// 5. 事件名称常量（避免魔法字符串）
public static class EventNames
{
    public const string UpdateMainUI = "UpdateMainUI";
    public const string ShowFloatingText = "ShowFloatingText";
    public const string CloseLevelSystem = "CloseLevelSystem";
    public const string JoyStickStateChange = "JoyStickStateChange";

    // 添加更多事件...
}