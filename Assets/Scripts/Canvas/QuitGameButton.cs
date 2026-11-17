using UnityEngine;

public class QuitGameButton : MonoBehaviour
{
    public void QuitGame()
    {
    
        PlayerPrefs.Save();

        #if UNITY_EDITOR              
        
        UnityEditor.EditorApplication.isPlaying = false;
        
        #else
                Application.Quit();
        #endif
    }
}