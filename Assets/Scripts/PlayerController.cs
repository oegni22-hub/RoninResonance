using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed;
    [SerializeField] 
    private float life;
    [SerializeField] 
    private float maxLife;
    [SerializeField]
    private int damage;

    [SerializeField]
    private float parryCoolDown;
    
    private bool isDead;
    [SerializeField] private Tutorial tutorial;
    
    [SerializeField] private Image staminaBar;
    
    //calavera
    [SerializeField] private GameObject calavera;
    
    private Rigidbody rb;
    private Animator animator;
    private bool parry = false;
    private bool parryed = false;
    [SerializeField] PlayerWeapon  playerWeapon;
    [SerializeField] private float tParryed;

    private GameObject enemy;
    
    public Transform cam;
    
    public float mouseSensitivity = 0.12f;
    public float cameraDistance = 5f;
    public float cameraHeight = 1.6f;
    
    private float yaw;
    private float pitch;
    
    //audios
    [SerializeField] private AudioClip ParrySFX;
    [SerializeField] private AudioClip DeathSFX;
    //[SerializeField] private AudioClip contraSFX;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }
        Look();
        
        //Parry
        if (Input.GetButtonDown("Fire2") && !parry)
        {
            StartCoroutine(Parry());
        }

        //Atac post parry
        if (parryed && Input.GetButtonDown("Fire1"))
        {
            animator.SetTrigger("Attack");
            enemy.gameObject.GetComponentInParent<EnemyController>().TakeDamage(damage);
            parryed = false;
            StopCoroutine("ParryedDuration");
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
        StartCoroutine(StaminaBar());
        //Si las dos armas coinciden en el momento correcto se informan entre si y lo devuelven
        AudioManager.instance.PlaySfx(ParrySFX);
        playerWeapon.ParryTrue();
        yield return new WaitForSeconds(parryCoolDown);
        parry = false;
        playerWeapon.ParryFalse();
    }

    IEnumerator StaminaBar()
    {
        staminaBar.fillAmount = 0;
        for (float i = 0; i < parryCoolDown; i += Time.deltaTime)
        {
            staminaBar.fillAmount = i / parryCoolDown;
            yield return null;
        }
        staminaBar.fillAmount = 1;
    }

    IEnumerator ParryedDuration()
    {
        //Mientras dura el temporizador se puede hacer el contraataque, una vez acaba se desactiva
        for (float i = 0; i < tParryed; i += Time.deltaTime)
        {
            //AudioManager.instance.PlaySfx(contraSFX);
            yield return null;
        }
        parryed = false;
    }

    //Si el enemigo confirma, el parry se mantiene la posivilidad de atacar durante un tiempo
    public void ParryedTrue()
    {
        parryed = true;
        StartCoroutine(ParryedDuration());
    }
    
    //Recibir daño
    public void TakeDamage(int _damage)
    {
        life -= _damage;
        tutorial.UpdateLifeBar(life);
        if (life <= 0)
        {
            isDead = true;
            AudioManager.instance.PlaySfx(DeathSFX);
            //calavera que indica muerte
            animator.SetBool("isDead", true);
            calavera.SetActive(true);
            tutorial.GameOver();
        }
    }
    public void SetEnemy(GameObject _enemy)
    {
        enemy = _enemy;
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
