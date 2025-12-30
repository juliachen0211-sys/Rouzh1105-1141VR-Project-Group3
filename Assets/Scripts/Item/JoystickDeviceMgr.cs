using System;
using System.Linq;
using Google.XR.Cardboard;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using TMPro;

public class JoystickDeviceMgr : SingletonMonoDontDestroy<JoystickDeviceMgr>
{
    public InputDevice currentDevice;
    private bool isControllerConnected;
    [HideInInspector] public bool LeftBtn;
    [HideInInspector] public bool RihgtBtn;
    [HideInInspector] public bool UpBtn;
    [HideInInspector] public bool DownBtn;


    void Start()
    {
        // 初次扫描
        TryConnect8BitDo();

        // 监听设备插拔
        InputSystem.onDeviceChange += OnDeviceChanged;
    }

    void OnDestroy()
    {
        InputSystem.onDeviceChange -= OnDeviceChanged;
    }

    void Update()
    {
        if (isControllerConnected && currentDevice != null)
        {
            TestSpecificButtons();
        }
    }

    void OnDeviceChanged(InputDevice device, InputDeviceChange change)
    {
        Debug.Log($"Device {device.name} {change}");

        // bool is8BitDo = device.name.Contains("8BitDo");
        bool is8BitDo = device.name.Contains("AndroidGamepad");
        if (change == InputDeviceChange.Added && is8BitDo)
        {
            ConnectDevice(device);
        }
        else if (change == InputDeviceChange.Removed &&
                 currentDevice != null &&
                 currentDevice.deviceId == device.deviceId)
        {
            DisconnectDevice();
        }
    }

    void TryConnect8BitDo()
    {
        var device = Find8BitDoDevice();
        if (device != null)
        {
            ConnectDevice(device);
        }
        else if (!isControllerConnected)
        {
            // 初始未连接
            HandleConnectionState(false, null);
        }
    }

    InputDevice Find8BitDoDevice()
    {
#if UNITY_ANDROID
        if (Application.isEditor)
        {
            foreach (var device in InputSystem.devices)
            {
                if (device.name.Contains("8BitDo"))
                    return device;
            }
        }

        return InputSystem.devices
            .FirstOrDefault(d => d.layout == "AndroidGamepadWithDpadAxes");

#endif
    }

    void ConnectDevice(InputDevice device)
    {
        if (isControllerConnected && currentDevice?.deviceId == device.deviceId) return; // 防止重复连接

        currentDevice = device;
        HandleConnectionState(true, device);
    }

    void DisconnectDevice()
    {
        currentDevice = null;
        HandleConnectionState(false, null);
    }

    void HandleConnectionState(bool connected, InputDevice device)
    {
        isControllerConnected = connected;

        EventSystem.Trigger(EventNames.JoyStickStateChange, new Tuple<bool>(!connected));

        if (connected)
        {
            Debug.Log($"8BitDo 控制器已连接: {device.name} (Layout: {device.layout})");
            ShowFloatingText("手柄控制器已連接", Color.green);
        }
        else
        {
            Debug.Log("8BitDo 控制器已断开。");
            ShowFloatingText("手柄控制器已斷開", Color.red);
        }
    }


    void ShowFloatingText(string message, Color color)
    {
        EventSystem.Trigger(EventNames.ShowFloatingText, new FloatingTextData(message, 0, color));
    }

    void TestSpecificButtons()
    {
        if (currentDevice != null)
        {
            // 遍历所有控件，按 displayName 或 path 匹配
            foreach (var control in currentDevice.allControls)
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                    if (control.displayName == "Button South" && control is ButtonControl btn && btn.wasPressedThisFrame)
                    {
                        Debug.Log("Button South 按钮按下！");
                        Api.ButtonAPressed = true;
                    }

                    if (control.displayName == "Left Stick Left" && control is ButtonControl btnLeft &&
                        btnLeft.wasPressedThisFrame)
                    {
                        Debug.Log("Left Stick Left 按钮按下！");
                        LeftBtn = true;
                    }

                    if (control.displayName == "Left Stick Right" && control is ButtonControl btnRight &&
                        btnRight.wasPressedThisFrame)
                    {
                        Debug.Log("Left Stick Right 按钮按下！");
                        RihgtBtn = true;
                    }

                    if (control.displayName == "Left Stick Up" && control is ButtonControl btnUp &&
                        btnUp.wasPressedThisFrame)
                    {
                        Debug.Log("Left Stick Up 按钮按下！");
                        UpBtn = true;
                    }

                    if (control.displayName == "Left Stick Down" && control is ButtonControl btnDown &&
                        btnDown.wasPressedThisFrame)
                    {
                        Debug.Log("Left Stick Down 按钮按下！");
                        DownBtn = true;
                    }
#elif UNITY_ANDROID
                if (Application.isEditor)
                {
                    if (control.displayName == "Trigger" && control is ButtonControl btn && btn.wasPressedThisFrame)
                    {
                        Debug.Log("A 按钮按下！");
                        Api.ButtonAPressed = true;
                    }

                    if (control.displayName == "Stick Left" && control is ButtonControl btnLeft &&
                        btnLeft.wasPressedThisFrame)
                    {
                        Debug.Log("Stick Left 按钮按下！");
                        LeftBtn = true;
                    }

                    if (control.displayName == "Stick Right" && control is ButtonControl btnRight &&
                        btnRight.wasPressedThisFrame)
                    {
                        Debug.Log("Stick Right 按钮按下！");
                        RihgtBtn = true;
                    }

                    if (control.displayName == "Stick Up" && control is ButtonControl btnUp &&
                        btnUp.wasPressedThisFrame)
                    {
                        Debug.Log("Stick Up 按钮按下！");
                        UpBtn = true;
                    }

                    if (control.displayName == "Stick Down" && control is ButtonControl btnDown &&
                        btnDown.wasPressedThisFrame)
                    {
                        Debug.Log("Stick Down 按钮按下！");
                        DownBtn = true;
                    }
                }
#endif
            }
        }
    }
}