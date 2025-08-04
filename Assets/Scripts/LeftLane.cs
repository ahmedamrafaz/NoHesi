using UnityEngine;

public class LeftLane : MonoBehaviour
{
    public Rigidbody carforce;
    public float forwardforce = 3000f;

    // Update is called once per frame
    void Update()
    {
        carforce.AddForce(0, 0, forwardforce * Time.deltaTime);//forward force 
    }
}
