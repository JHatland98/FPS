using UnityEngine;
using UnityEngine.SceneManagement;

public class GameoverReset : MonoBehaviour
{
    public void ReplayGame()
    {
        // Loads the next scene in the Build Settings queue (Index 1)
        SceneManager.LoadScene(0);
    }
}
