using UnityEngine;

public class CursorControl : MonoBehaviour
{
    void OnEnable()
    {
        SetCursor(false);
        GameManager.Won += Show;
        GameManager.Lost += Show;
    }

    void OnDisable()
    {
        GameManager.Won -= Show;
        GameManager.Lost -= Show;
        SetCursor(true);
    }

    void Show() => SetCursor(true);

    static void SetCursor(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    }
}