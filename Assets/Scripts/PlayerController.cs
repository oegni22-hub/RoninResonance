using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed;
    
    private Rigidbody rb;
    private Animator animator;
    private bool parry = false;
    private PlayerWeapon  playerWeapon;
    
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
        playerWeapon = transform.GetChild(3).GetComponent<PlayerWeapon>();
    }

    void Update()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");
        rb.linearVelocity = new Vector3(inputX, 0,inputZ) * speed;
        //rb.linearVelocity = new Vector3(0,0,inputY) * speed;
        //rb.linearVelocityY = speed *  inputY;
        
        if (Input.GetButtonDown("Fire1") && !parry)
        {
            StartCoroutine(Parry());
        }
    }

    IEnumerator Parry()
    {
        animator.SetTrigger("Parry");
        parry = true;
        playerWeapon.ParryTrue();
        yield return new WaitForSeconds(0.2f);
        parry = false;
        playerWeapon.ParryFalse();
    }


}
