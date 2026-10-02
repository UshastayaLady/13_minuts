using UnityEngine;

public class MouseView : MonoBehaviour
{
    [SerializeField] private Texture2D _cursorUsual;
    [SerializeField] private Texture2D _cursorInteractive;

    public void ChangeViewCursor(Texture2D _cursorInteractive)
    {
        Vector2 hotspot = new Vector2(_cursorInteractive.width/2, _cursorInteractive.height / 2);
        Cursor.SetCursor(_cursorInteractive, hotspot, CursorMode.Auto);
    }

    private void ChangeViewCursorOnUsual()
    {
        ChangeViewCursor(_cursorUsual);
    }
}
