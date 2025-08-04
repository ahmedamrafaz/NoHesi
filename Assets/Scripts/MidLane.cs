using UnityEngine;

public class MidLane : MonoBehaviour
{
    public Rigidbody carforce;
    public float forwardforce = 500f;

    // Update is called once per frame
    void Update()
    {
        carforce.AddForce(0, 0, forwardforce * Time.deltaTime);//forward force 
    }
}
