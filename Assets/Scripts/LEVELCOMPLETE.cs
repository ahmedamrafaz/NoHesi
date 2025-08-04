using UnityEngine;
using UnityEngine.SceneManagement;

public class LEVELCOMPLETE : MonoBehaviour
{
   public void loadnextlevel() 
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
