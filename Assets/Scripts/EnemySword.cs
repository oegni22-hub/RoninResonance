using UnityEngine;

public class EnemySword : MonoBehaviour
{
    [SerializeField] private int damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void OnTriggerEnter (Collider col)
    {
        if (col.gameObject.tag == "Player" && transform.parent.gameObject.GetComponent<EnemyController>().parry == false)
        {
            col.transform.GetComponent<PlayerController>().TakeDamage(damage);
        }
    }
}
