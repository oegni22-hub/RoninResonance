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
    private bool parryed = false;
    private PlayerWeapon  playerWeapon;
    [SerializeField] private float tParryed;
    
    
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
        
        if (Input.GetButtonDown("Fire2") && !parry)
        {
            StartCoroutine(Parry());
        }

        if (parryed && Input.GetButtonDown("Fire1"))
        {
            animator.SetTrigger("Attack");
            parryed = false;
            StopCoroutine("ParryedDuration");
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

    IEnumerator ParryedDuration()
    {
        for (float i = 0; i < tParryed; i += Time.deltaTime)
        {
            yield return null;
        }
        parryed = false;
    }

    public void ParryedTrue()
    {
        parryed = true;
        StartCoroutine(ParryedDuration());
    }


}
