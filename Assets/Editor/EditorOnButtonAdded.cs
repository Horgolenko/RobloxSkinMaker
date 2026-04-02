using UIMalevolence.UtilsFrameworkMalevolence;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

[InitializeOnLoad]
public class EditorOnButtonAdded
{
    static EditorOnButtonAdded()
    {
        // EditorApplication.hierarchyChanged -= EditorApplicationOnhierarchyChanged;
        // EditorApplication.hierarchyChanged += EditorApplicationOnhierarchyChanged;
        //
        // ObjectFactory.componentWasAdded -= HandleComponentAdded;
        // ObjectFactory.componentWasAdded += HandleComponentAdded;
        //
        // EditorApplication.quitting -= OnEditorQuiting;
        // EditorApplication.quitting += OnEditorQuiting;
    }

    private static void EditorApplicationOnhierarchyChanged()
    {
        var buttons = Resources.FindObjectsOfTypeAll<Button>();

        foreach (var button in buttons)
        {
            if (!button.TryGetComponent<AnimateScaleOfButtonMalevolence>(out var scale))
            {
                button.gameObject.AddComponent<AnimateScaleOfButtonMalevolence>();
            }
            if (!button.TryGetComponent<ActionButtonMalevolence>(out var view))
            {
                button.gameObject.AddComponent<ActionButtonMalevolence>();
            }
        }
    }

    private static void HandleComponentAdded(Component obj)
    {
        if (obj is Button button)
        {
            if (!button.TryGetComponent<AnimateScaleOfButtonMalevolence>(out var scale))
            {
                button.gameObject.AddComponent<AnimateScaleOfButtonMalevolence>();
            }
            if (!button.TryGetComponent<ActionButtonMalevolence>(out var view))
            {
                button.gameObject.AddComponent<ActionButtonMalevolence>();
            }
        }
    }

    private static void OnEditorQuiting()
    {
        ObjectFactory.componentWasAdded -= HandleComponentAdded;
        EditorApplication.quitting -= OnEditorQuiting;
        EditorApplication.hierarchyChanged -= EditorApplicationOnhierarchyChanged;
    }
}
