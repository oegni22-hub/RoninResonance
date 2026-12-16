using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed;
    
    private Rigidbody rb;
    private Animator animator;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");
        rb.linearVelocity = new Vector3(inputX, 0,inputZ) * speed;
        //rb.linearVelocity = new Vector3(0,0,inputY) * speed;
        //rb.linearVelocityY = speed *  inputY;
        
        if (Input.GetButtonDown("Fire1"))
        {
            animator.SetTrigger("Parry");
        }
    }
    
}
