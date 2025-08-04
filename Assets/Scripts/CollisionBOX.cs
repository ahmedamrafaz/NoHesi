using UnityEngine;

public class CollisionBOX : MonoBehaviour
{
    public PlayerMovment movment;
    void OnCollisionEnter(Collision collisioninfo)
    {
        if (collisioninfo.collider.tag=="RED BOX")
        {
            movment.enabled = false; //disable player movment
            FindObjectOfType<GameSitting>().endgame();
           
        }
    }
}
