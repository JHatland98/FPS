using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // Loads the next scene in the Build Settings queue (Index 1)
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        // Hides the cursor
        Cursor.visible = false;

        // Optional: Locks the cursor to the center of the screen (best for FPS/3D games)
        // Use CursorLockMode.Confined if you want it invisible but still moving inside the window
        Cursor.lockState = CursorLockMode.Locked;
    }
}
