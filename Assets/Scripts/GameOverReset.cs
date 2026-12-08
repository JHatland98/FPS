using UnityEngine;
using UnityEngine.SceneManagement;

public class GameoverReset : MonoBehaviour
{
    void Start()
    {
         // Unlock the cursor so it can move freely
        Cursor.lockState = CursorLockMode.None;
        
        // Make the cursor visible
        Cursor.visible = true;
    }

    public void ReplayGame()
    {
        // Loads the next scene in the Build Settings queue (Index 1)
        SceneManager.LoadScene(0);
    }
}
