using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class movec : MonoBehaviour
{
    public float speed = 1f;
    public float jumpf = 2f;
    private Rigidbody rb;
    private Vector2 moveinput;

    private void Awake()
    {
        rb= GetComponent<Rigidbody>();
    }

    public void OnMove(InputValue value)
    {
        moveinput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if(value.isPressed)
        {
            rb.AddForce(Vector3.up * jumpf, ForceMode.Impulse);
        }
    }

    private void FixedUpdate()
    {
        movecharacter();
    }

    private void movecharacter()
    {
        Vector3 movoment = new Vector3(moveinput.x, 0, moveinput.y);
        rb.linearVelocity = new Vector3(movoment.x,rb.linearVelocity.y,movoment.z);
    }


}
