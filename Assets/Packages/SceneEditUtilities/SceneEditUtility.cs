#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Linq;

namespace SceneEditUtilities {
public static class SceneEditUtility
{
    // NOTE:
    // Most functions need EditorApplication.RepaintHierarchyWindow()
    // to show latest status in Hierarchy.

    public static void DisablePickingAll(bool includeInactive = true)
    {
        if (includeInactive)
        {
            SceneVisibilityManager.instance.DisableAllPicking();
        }
        else
        {
            var gameObjects = FindObjectsOfType<Transform>(false).Select(t => t.gameObject).ToArray();
            SceneVisibilityManager.instance.DisablePicking(gameObjects, false);
        }
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void EnablePickingAll(bool includeInactive = true)
    {
        if (includeInactive)
        {
            SceneVisibilityManager.instance.EnableAllPicking();
        }
        else
        {
            var gameObjects = FindObjectsOfType<Transform>(false).Select(t => t.gameObject).ToArray();
            SceneVisibilityManager.instance.EnablePicking(gameObjects, false);
        }
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void DisablePickingByType<T>(bool includeInactive = true) where T : Component
    {
        var gameObjects = FindObjectsOfType<T>(includeInactive).Select(t => t.gameObject).ToArray();
        SceneVisibilityManager.instance.DisablePicking(gameObjects, false);
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void EnablePickingByType<T>(bool includeInactive = true) where T : Component
    {
        var gameObjects = FindObjectsOfType<T>(includeInactive).Select(t => t.gameObject).ToArray();
        SceneVisibilityManager.instance.EnablePicking(gameObjects, false);
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void TogglePickingByType<T>(bool includeInactive = true) where T : Component
    {
        var gameObjects = FindObjectsOfType<T>(includeInactive).Select(t => t.gameObject).Distinct().ToArray();
        foreach (var gameObject in gameObjects)
        {
            SceneVisibilityManager.instance.TogglePicking(gameObject, false);
        }
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void HideByType<T>(bool includeInactive = true) where T : Component
    {
        var gameObjects = FindObjectsOfType<T>(includeInactive).Select(t => t.gameObject).ToArray();
        SceneVisibilityManager.instance.Hide(gameObjects, false);
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void ShowByType<T>(bool includeInactive = true) where T : Component
    {
        var gameObjects = FindObjectsOfType<T>(includeInactive).Select(t => t.gameObject).ToArray();
        SceneVisibilityManager.instance.Show(gameObjects, false);
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void ToggleVisibilityByType<T>(bool includeInactive = true) where T : Component
    {
        var gameObjects = FindObjectsOfType<T>(includeInactive).Select(t => t.gameObject).Distinct().ToArray();
        foreach (var gameObject in gameObjects)
        {
            SceneVisibilityManager.instance.ToggleVisibility(gameObject, false);
        }
        EditorApplication.RepaintHierarchyWindow();
    }

    public static T[] FindObjectsOfType<T>(bool includeInactive = true) where T : Object
    {
        var findObjectsInactive = includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude;
        return Object.FindObjectsByType<T>(findObjectsInactive, FindObjectsSortMode.None);
    }

    public static bool IsSelected(this GameObject gameObject)
    {
        return Selection.Contains(gameObject);
    }

    public static bool IsOnlySelected(this GameObject gameObject)
    {
        var gameObjects = Selection.gameObjects;
        return gameObjects.Length == 1 && gameObjects[0] == gameObject;
    }

    public static T[] GetSelectedObjectsOfType<T>() where T : Component
    {
        // NOTE:
        // Selection.gameObjects also contains Prefab assets selected in the Project window.
        // So excludes them by checking the scene.
        return Selection.gameObjects.Where(gameObject => gameObject.scene.IsValid())
                                    .SelectMany(gameObject => gameObject.GetComponentsInChildren<T>(true))
                                    .Distinct().ToArray();
    }
}}

#endif