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
    //[SerializeField]
    //private Animator anim;
    [SerializeField] 
    private bool canAttack = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        /*if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log(distance);
        }*/
        distance = Vector3.Distance(player.position, transform.position);
        if (following && distance >= distanceToAttack)
        {
            transform.LookAt(player);
            rb.linearVelocity = transform.forward * speed;
        }

        if (distance <= distanceToAttack && canAttack)
        {
            canAttack = false;
            Debug.Log("Empiezo ataque");
            StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        following = false;
        //Animación ataque
        Debug.Log("ataque");
        yield return new WaitForSeconds(1);
        canAttack = true;
    }
    
    public void SetPlayer(Transform _player)
    {
        player = _player;
        following = true;
    }
}
