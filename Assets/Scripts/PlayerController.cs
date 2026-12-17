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
    [SerializeField] private bool parryed = false;
    private PlayerWeapon  playerWeapon;
    [SerializeField] private float tParryed;
    private int comboParry;
    [SerializeField] private float durationParryCombo;
    private float timeCombo;
    private bool parryCombo = false;
    
    public Transform cam;
    
    public float mouseSensitivity = 0.12f;
    public float cameraDistance = 5f;
    public float cameraHeight = 1.6f;
    
    private float yaw;
    private float pitch;
    
    
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.Locked;
        rb.freezeRotation = true;
        playerWeapon = transform.GetChild(3).GetComponent<PlayerWeapon>();
    }

    void Update()
    {
        Look();
        /*float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");
        rb.linearVelocity = new Vector3(inputX, 0,inputZ) * speed;*/
        
        if (Input.GetButtonDown("Fire2") && !parry)
        {
            StartCoroutine(Parry());
        }

        if (parryed && Input.GetButtonDown("Fire1"))
        {
            animator.SetBool("Attack", true);
            parryed = false;
            StopCoroutine("ParryedDuration");
            comboParry++;
            parryCombo = true;
            StartCoroutine(ComboParryDuration());
        }

        if (comboParry < 2 && parryCombo == true && timeCombo > durationParryCombo/2)
        {
            comboParry++;
            timeCombo = 0;
        }
    }
    
    private void FixedUpdate()
    {
        Move();
    }
    
    private void LateUpdate()
    {
        PositionCamera();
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
        tParryed = 0;
        parryed = false;
    }

    IEnumerator ComboParryDuration()
    {
        while (timeCombo < durationParryCombo)
        {
            timeCombo += Time.deltaTime;
            yield return null;
        }
        parryCombo = false;
        animator.SetBool("Attack", false);
        comboParry = 0;
    }

    public void ParryedTrue()
    {
        parryed = true;
        StartCoroutine(ParryedDuration());
    }
    
    void Look()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -40f, 70f);
        
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
    
    Vector3 GetMoveInput()
    {
        var kb = Keyboard.current;

        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        return new Vector3(x, 0f, z).normalized;
    }
    
    void PositionCamera()
    {
        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = transform.position + Vector3.up * cameraHeight;
        
        cam.position = focusPoint - camRotation* Vector3.forward * cameraDistance;
        cam.rotation = camRotation;
    }
    
    void Move()
    {
        Vector3 input = GetMoveInput();
        Vector3 moveDir = transform.forward * input.z + transform.right * input.x;
        
        Vector3 velocity = moveDir * speed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }
    
}
