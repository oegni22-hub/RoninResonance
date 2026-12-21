using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Transform player = null;
    private bool following;
    private Rigidbody rb;
    private float distance;
    [SerializeField] 
    private float distanceToAttackMax, distanceToAttackMin;
    [SerializeField] 
    private float speed;
    private Animator animator;
    [SerializeField] 
    private bool canAttack = true;
    private bool isDead = false;
    
    //audio
    [SerializeField] private AudioClip DeathSFX;

    [SerializeField] 
    private int life;

    [SerializeField] 
    private float attackCoolDown;

    [SerializeField] 
    private float attackDuration;
    public bool parry;

    [SerializeField] private SpriteRenderer guardia;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        canAttack = true;
        following = false;
        distance = distanceToAttackMax + 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            StopAllCoroutines();
            //el return estaba antes de "StopAllCoroutines();" y no se ejecutaba antes.
            return;
        }
        
        //Segueix al player
        if (following && player)
        {
            distance = Vector3.Distance(player.position, transform.position);
        }
        
        if (following && distance > distanceToAttackMin)
        {
            transform.LookAt(player);
            rb.linearVelocity = transform.forward * speed;
        } 
        
        //Ataca si toca
        if (canAttack && distance < distanceToAttackMax)
        {
            StartCoroutine(PreAttack());
        }
        
    }

    //Posició a l'espera de l'atac
    private IEnumerator PreAttack()
    {
        animator.SetTrigger("PreAttack");
        while (RythmController.instance.attackWindow == false)
        {
            yield return null;
        }
        StartCoroutine(Attack());
        //yield return null;
    }

    //Ataca
    private IEnumerator Attack()
    {
        canAttack = false;
        following = false;
        animator.SetTrigger("Attack");
        
        //S'espera per veure si li fan parry per fer la següent animació
        for (float i = 0; i < attackDuration; i += Time.deltaTime)
        {
            if (parry)
            {
                animator.SetBool("Parry", true);
                player.GetComponent<PlayerController>().ParryedTrue();
                StartCoroutine(GuardiaCoolDown());
            }
            yield return null;
        }
        following = true;
        yield return new WaitForSeconds(attackCoolDown);
        animator.SetBool("Parry", false);
        parry = false;
        canAttack = true;
    }

    IEnumerator GuardiaCoolDown()
    {
        guardia.size = new Vector2(0, guardia.size.y);
        for (float i = 0; i < 2.1667; i += Time.deltaTime)
        {
            guardia.size = new Vector2(Mathf.Lerp(0, 1.5f, i/2.1667f), guardia.size.y);
            yield return null;
        }
        guardia.size = new Vector2(1.5f, guardia.size.y);
    }

    public void TakeDamage(int _damage)
    {
        life -= _damage;
        if (life <= 0)
        {
            isDead = true;
            AudioManager.instance.PlaySfx(DeathSFX);
            Destroy(this.gameObject, 1f);
        }
    }
    
    public void SetPlayer(Transform _player)
    {
        player = _player;
        following = true;
    }
    
}

