using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField]private bool parry = false;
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
    }

    public void ParryTrue()
    {
        parry = true;
    }

    public void ParryFalse()
    {
        parry = false;
    }
}
