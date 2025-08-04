using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jumb : MonoBehaviour { 
    public Rigidbody force;
    public float jumbforce = 10f;
    public bool PlayeronGround = true;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey("w")&& PlayeronGround)
        {
            force.AddForce(0, jumbforce * Time.deltaTime, 0, ForceMode.VelocityChange);//right force
            PlayeronGround= false;
        }
    }
    void OnCollisionEnter(Collision collisioninfo)
    {
        if (collisioninfo.collider.tag == "Floor")
        {
            PlayeronGround = true;
        }
    }
}
