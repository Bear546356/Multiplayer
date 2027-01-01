using UnityEngine;
using PurrNet.Cheetah;

public class PlayerMovement : SimulatedIdentity
{
    public float walkSpeed = 5;
    public float runSpeed = 10;
    public float curSpeed;


    [Simulate]
    private void Move()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            curSpeed = runSpeed;
        }
        else
        {
            curSpeed = walkSpeed;
        }

        var input = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        
        transform.position += input.normalized * curSpeed * Match.deltaTime;

        if(input != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(input);
        }
    }

}
