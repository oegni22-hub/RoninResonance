using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    private bool parry = false;
    private bool attacking = false;

    private GameObject enemyParryed;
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
            enemyParryed = col.gameObject;
            transform.parent.GetComponent<PlayerController>().SetEnemy(enemyParryed);
            parry = false;
        }
        
    }

    /*private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Enemy" && attacking)
        {
            col.gameObject.GetComponent<EnemyController>().TakeDamage(damage);
        }
    }*/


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
