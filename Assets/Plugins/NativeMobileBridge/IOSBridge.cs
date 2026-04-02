using System;
using System.Runtime.InteropServices;
using UnityEngine;

public static class IOSBridge
{
    // Import the native method from Objective-C
    [DllImport("__Internal")]
    private static extern void OpenURLAsync(string urlString);

    // Method to open URL asynchronously
    public static void OpenURL(string urlString)
    {
#if UNITY_IOS && !UNITY_EDITOR
        // Call the native method passing the URL string and completion handler
        OpenURLAsync(urlString);
#else 
        Application.OpenURL(urlString);
#endif
    }
}
