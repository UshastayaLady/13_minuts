
public interface IInteractive 
{
    MouseVariant CursorVariant { get; }

    public void LaunchingInteractive();

    public void ShowInteractive();

    public void HideInteractive();
}
