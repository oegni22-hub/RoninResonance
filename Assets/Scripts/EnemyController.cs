using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Transform player;
    private bool following;
    private Rigidbody rb;
    private float distance;
    [SerializeField] 
    private float distanceToAttack;
    [SerializeField] 
    private float speed;
    private Animator animator;
    [SerializeField] 
    private bool canAttack = true;

    [SerializeField] 
    private float attackCoolDown;
    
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
        
        distance = Vector3.Distance(player.position, transform.position);
        if (following && distance > distanceToAttack)
        {
            transform.LookAt(player);
            rb.linearVelocity = transform.forward * speed;
        } /*else if (distance <= distanceToAttack && canAttack)
        {
            canAttack = false;
            StartCoroutine(Attack());
        }*/
        

        if (RythmController.instance.attackWindow == true && canAttack && distance < distanceToAttack)
        {
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        canAttack = false;
        following = false;
        //Animación ataque
        animator.SetTrigger("Attack");
        yield return new WaitForSeconds(attackCoolDown);
        canAttack = true;
    }
    
    public void SetPlayer(Transform _player)
    {
        player = _player;
        following = true;
    }
}

