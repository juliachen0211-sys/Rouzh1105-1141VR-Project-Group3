#if UNITY_ANDROID
using UnityEngine;

public class BluetoothPermission : MonoBehaviour
{
    void Start()
    {
        if (Application.platform != RuntimePlatform.Android) return;

        using (var ajc = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        {
            var activity = ajc.GetStatic<AndroidJavaObject>("currentActivity");
            var clazz = new AndroidJavaClass("androidx.core.app.ActivityCompat");

            string[] permissions = new string[]
            {
                "android.permission.BLUETOOTH_SCAN",
                "android.permission.BLUETOOTH_CONNECT",
                "android.permission.ACCESS_FINE_LOCATION"
            };

            clazz.CallStatic("requestPermissions", activity, permissions, 0);
        }
    }
}
#endif