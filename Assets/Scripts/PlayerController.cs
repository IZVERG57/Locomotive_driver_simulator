using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public static float jumpForce;

    [Header("Inputs")]
    public float verticalAxis;
    public float horizontalAxis;
    Vector3 moveDirection;
    int time = 0;

    [Header("GroundChecks")]
    bool isGrounded;
    public KeyCode jumpButton = KeyCode.Space;
    public static bool readyToJump;
    public LayerMask whatisGround;

    [Header("Components")]
    public Rigidbody rb;
    public Rigidbody rbGround;


    public Transform orientation;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump = true; 
    }
    void MovePlayer()
    {
        moveDirection = orientation.forward * verticalAxis + orientation.right * horizontalAxis;

        rb.AddForce(moveDirection * moveSpeed * 1f);
    }
    void MyInput()
    {
        horizontalAxis = Input.GetAxisRaw("Horizontal");
        verticalAxis = Input.GetAxisRaw("Vertical");
    }
    void Jump()
    {
        if (readyToJump && Input.GetKeyDown(jumpButton))
        {
            rb.velocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);
            rb.AddForce(orientation.up*5f,ForceMode.Impulse);
            time = 0;
            readyToJump = false;
        }
    }
    void Update()
    {
        MyInput();
        Jump();
        time++;
    }
    private void FixedUpdate()
    {
        MovePlayer();
    }
    private void OnCollisionStay(Collision collision)
    {
        if (readyToJump != true) 
        { 
            if (rbGround.tag == "ground" && time >100)
            {
                readyToJump = true;
            }
        }
    }
}
