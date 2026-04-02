using System.Runtime.InteropServices;
using UnityEngine;

namespace Plugins.Clipboard
{
    public class ClipboardController
    {
        public static void Copy(string text)
        {
#if UNITY_EDITOR
        CopyTextUnityEditor(text);
#elif UNITY_ANDROID && !UNITY_EDITOR
        CopyTextAndroid(text);
#elif UNITY_IOS && !UNITY_EDITOR
        CopyTextIOS(text);
#endif
        }
        
#if UNITY_EDITOR
        private static void CopyTextUnityEditor(string text)
        {
            GUIUtility.systemCopyBuffer = text;
        }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
    private static void CopyTextAndroid(string text)
    {
        using (var activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity"))
        using (var clipboardManager = activity.Call<AndroidJavaObject>("getSystemService", "clipboard"))
        using (var clip = new AndroidJavaClass("android.content.ClipData").CallStatic<AndroidJavaObject>("newPlainText", new object[] { "label", text }))
        {
            clipboardManager.Call("setPrimaryClip", clip);
        }
    }
#endif

#if UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void _CopyTextIOS(string text);

    private static void CopyTextIOS(string text)
    {
        _CopyTextIOS(text);
    }
#endif
    }
}