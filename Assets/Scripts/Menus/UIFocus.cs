using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class UIFocus
{
    public static void Select(Selectable first)
    {
        if (first == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(first.gameObject);
    }
}