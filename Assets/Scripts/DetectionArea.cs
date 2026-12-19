using UnityEngine;

public class DetectionArea : MonoBehaviour
{
    private EnemyController enemy;
    
    void Start()
    {
        enemy = transform.parent.GetComponent<EnemyController>();
    }

    //Avisa al enemy para que inicie el seguimiento del player
    void OnTriggerEnter(Collider col)
    {
        if (col.tag == "Player")
        {
            enemy.SetPlayer(col.transform);
        }
    }
}
