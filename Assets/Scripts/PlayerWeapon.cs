using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    private bool parry = false;
    private bool attacking = false;
    [SerializeField]private int damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Weapon" && parry)
        {
            col.transform.parent.GetComponent<EnemyController>().parry = true;
            parry = false;
        }

        if (col.tag == "Enemy" && attacking)
        {
            col.GetComponent<EnemyController>().TakeDamage(damage);
        }
    }

    public void ParryTrue()
    {
        parry = true;
    }

    public void ParryFalse()
    {
        parry = false;
    }

    public void AttackingTrue()
    {
        attacking = true;
    }
    public void AttackingFalse()
    {
        attacking = false;
    }
}
