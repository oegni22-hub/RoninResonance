using System.Collections;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private Transform player;
    [SerializeField]
    private Vector3 offset;
    [SerializeField]
    [Tooltip("X = Valor de X Min, Y = Valor de X Max")]
    private Vector3 limitX;
    [SerializeField]
    [Tooltip("X = Valor de Y Min, Y = Valor de Y Max")]
    private Vector3 limitY;
    /*[SerializeField]
    [Tooltip("X = Valor de Z Min, Y = Valor de Z Max")]
    private Vector2 limitZ;*/
    
    [SerializeField]
    private float rotationX, rotationY, rotationZ;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    //Testeo
    void Update()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        float x = Mathf.Clamp(player.position.x + offset.x, limitX.x, limitX.y);
        float y = Mathf.Clamp(player.position.y + offset.y, limitY.x, limitY.y);
        float z = player.position.z +  offset.z;
        
        transform.position = new Vector3(x, y, z);
        transform.rotation = Quaternion.Euler(rotationX, rotationY, rotationZ);
        
    }
}
