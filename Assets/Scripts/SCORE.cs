using UnityEngine;
using UnityEngine.UI;
public class SCORE : MonoBehaviour
{
    public Transform player;
    public Text scoretext;
    
    // Update is called once per frame
    void Update()
    {
        scoretext.text = player.position.z.ToString("0"); // converting player position to string to print
    }
}
