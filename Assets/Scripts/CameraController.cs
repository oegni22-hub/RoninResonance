using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    
    //public Transform cam;
    
    //public float moveSpeed = 10f;
    
    public float mouseSensitivity = 0.12f;
    public float cameraDistance = 5f;
    public float cameraHeight = 1.6f;
    
    private Rigidbody rb;
    private float yaw;
    private float pitch;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    // Update is called once per frame
    void Update()
    {
        //Look();
    }

    private void FixedUpdate()
    {
        //Move();
    }

    private void LateUpdate()
    {
        //PositionCamera();
    }

    public void Look()
    {
        Debug.Log("Looking");
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        yaw += mouseDelta.x * mouseSensitivity;
        pitch -= mouseDelta.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -40f, 70f);
        
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    /*Vector3 GetMoveInput()
    {
        var kb = Keyboard.current;

        float x = 0f, z = 0f;
        if (kb.wKey.isPressed) z += 1f;
        if (kb.sKey.isPressed) z -= 1f;
        if (kb.dKey.isPressed) x += 1f;
        if (kb.aKey.isPressed) x -= 1f;
        return new Vector3(x, 0f, z).normalized;
    }*/

    public void PositionCamera()
    {
        Debug.Log("Positioning");
        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = transform.parent.position + Vector3.up * cameraHeight;
        
        transform.position = focusPoint - camRotation * Vector3.forward * cameraDistance;
        transform.rotation = camRotation;
    }

    /*void Move()
    {
        Vector3 input = GetMoveInput();
        Vector3 moveDir = transform.forward * input.z + transform.right * input.x;
        
        Vector3 velocity = moveDir * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }*/
    
    /*[SerializeField]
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
    private Vector2 limitZ;
    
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
        
    }*/
}
