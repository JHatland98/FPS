using UnityEngine;


public class QuitGame : MonoBehaviour
{
       void Start()
    {
        // Unlock the cursor so it can move freely
        Cursor.lockState = CursorLockMode.None;
        
        // Make the cursor visible
        Cursor.visible = true;
    }
    public void LeaveGame()
    {

        Application.Quit();
    }
}
