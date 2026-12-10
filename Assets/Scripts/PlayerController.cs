using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed;
    
    private Rigidbody rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Delante");
        rb.linearVelocity = new Vector3(inputX, 0,inputZ) * speed;
        //rb.linearVelocity = new Vector3(0,0,inputY) * speed;
        //rb.linearVelocityY = speed *  inputY;
    }
}
