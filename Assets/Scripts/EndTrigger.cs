using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public GameObject completelvlUI;
    void OnCollisionEnter(Collision collisioninfo)
    {
        if (collisioninfo.collider.tag == "END")
        {
            Debug.Log("COMPLETELVL");
            completelvlUI.SetActive(true);

        }
    }
}
