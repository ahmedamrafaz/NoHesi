using UnityEngine;
public class PlayerMovment : MonoBehaviour
{
    public Rigidbody force;
    public float forwardforce = 3000f;
    public float sideforce= 15f;
    // Update is called once per frame
    void Update()
    {
        force.AddForce(0, 0, forwardforce * Time.deltaTime);//forward force 
          if(Input.GetKey("d"))
          {
            force.AddForce(sideforce * Time.deltaTime, 0, 0,ForceMode.VelocityChange);//right force
          }
          if (Input.GetKey("a"))
          {
            force.AddForce(-sideforce * Time.deltaTime, 0, 0,ForceMode.VelocityChange);//left force
          }
          if(force.position.y < -1f)
          {
            FindObjectOfType<GameSitting>().endgame();
          }
    }
}
        
        





