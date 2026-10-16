using UnityEngine;

public class MouseView : MonoBehaviour
{
    [SerializeField] private Texture2D _cursorUsual;
    [SerializeField] private Texture2D _cursorPoint;
    [SerializeField] private Texture2D _cursorInteractive;
    [SerializeField] private Texture2D _cursorDialogue;
    [SerializeField] private Texture2D _cursorTakeObject;

    [Header("Размер иконки по центру")]
    [SerializeField] private Vector2 _centerCursorSize = new Vector2(32f, 32f);

    private Texture2D _currentTexture;
    private bool _isFree;

    private void ApplyCursor()
    {
        Vector2 hotspot = _currentTexture != null
            ? new Vector2(
                _currentTexture.width / 2f,
                _currentTexture.height / 2f)
            : Vector2.zero;

        Cursor.SetCursor(
            _currentTexture,
            hotspot,
            CursorMode.Auto);
    }

    private void OnGUI()
    {
        if (_isFree || _currentTexture == null ||
            !Application.isFocused)
        {
            return;
        }

        Rect rect = new Rect(
            (Screen.width - _centerCursorSize.x) / 2f,
            (Screen.height - _centerCursorSize.y) / 2f,
            _centerCursorSize.x,
            _centerCursorSize.y);

        GUI.DrawTexture(rect, _currentTexture);
    }

    public void SetFreeCursor(bool isFree)
    {
        _isFree = isFree;

        Cursor.lockState = isFree
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = isFree;

        ChangeViewCursorOnUsual();
    }

    public void ChangeViewCursor(MouseVariant variant)
    {
        Texture2D texture = variant switch
        {
            MouseVariant.Dialogie => _cursorDialogue,
            MouseVariant.Interactive => _cursorInteractive,
            MouseVariant.TakeObject => _cursorTakeObject,
            _ => _cursorUsual
        };

        ChangeViewCursor(texture);
    }

    public void ChangeViewCursor(Texture2D texture)
    {
        _currentTexture = texture != null ? texture
            : (_isFree ? _cursorUsual : _cursorPoint);

        ApplyCursor();
    }

    public void ChangeViewCursorOnUsual()
    {
        ChangeViewCursor(_isFree ? _cursorUsual : _cursorPoint);
    }
}
