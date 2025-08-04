using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSitting : MonoBehaviour
{
    bool gameended = false;
    public float restartdelay = 1f;
    public GameObject completelvlUI;

    public void completelvl()
    {
        Debug.Log("COMPLETELVL");
        completelvlUI.SetActive(true);
    }

    public void endgame()
    {
        if (gameended == false)
        {
            gameended = true;
            Debug.Log("GAME OVER!");
            Invoke("Restart", restartdelay);

        }
    }
    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
}
