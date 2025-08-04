using UnityEngine;

public class RightLane : MonoBehaviour
{
    public Rigidbody carforce;
    public float forwardforce = 300f;

    // Update is called once per frame
    void Update()
    {
        carforce.AddForce(0, 0, forwardforce * Time.deltaTime);//forward force 
    }
}
