using UnityEngine;

[CreateAssetMenu(fileName = "KillPlayerAction", menuName = "Game/Actions/Kill Player")]
public class KillPlayerAction : RealityAction
{
    public override bool Execute()
    {
        var gameOverManager = Object.FindFirstObjectByType<GameOverManager>();

        if (gameOverManager == null || !gameOverManager.isActiveAndEnabled)
        {
            Debug.LogError("Не найден активный GameOverManager.", this);
            return false;
        }

        gameOverManager.KillPlayer();
        return true;
    }
}