using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Transform player;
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

    [SerializeField] 
    private int life;

    [SerializeField] 
    private float attackCoolDown;

    [SerializeField] 
    private float attackDuration;
    public bool parry;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        canAttack = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            return;
            StopAllCoroutines();
        }
        distance = Vector3.Distance(player.position, transform.position);
        if (following && distance > distanceToAttackMin)
        {
            transform.LookAt(player);
            rb.linearVelocity = transform.forward * speed;
        } 
        
        if (canAttack && distance < distanceToAttackMax)
        {
            StartCoroutine(PreAttack());
        }
    }

    private IEnumerator PreAttack()
    {
        animator.SetTrigger("PreAttack");
        while (RythmController.instance.attackWindow == false)
        {
            yield return null;
        }
        StartCoroutine(Attack());
    }

    private IEnumerator Attack()
    {
        canAttack = false;
        following = false;
        //Animación ataque
        animator.SetTrigger("Attack");
        for (float i = 0; i < attackDuration; i += Time.deltaTime)
        {
            if (parry)
            {
                animator.SetBool("Parry", true);
                player.GetComponent<PlayerController>().ParryedTrue();
            }
            yield return null;
        }
        following = true;
        yield return new WaitForSeconds(attackCoolDown);
        animator.SetBool("Parry", false);
        parry = false;
        canAttack = true;
    }

    public void TakeDamage(int _damage)
    {
        life -= _damage;
        if (life <= 0)
        {
            isDead = true;
            Destroy(this.gameObject, 1f);
        }
    }
    
    public void SetPlayer(Transform _player)
    {
        player = _player;
        following = true;
    }
    
}

