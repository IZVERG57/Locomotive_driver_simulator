using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamMover : MonoBehaviour
{
    public float sensX;
    public float sensY;
    //public GameObject cent;

    public Transform orientation;

    float xRotation;
    float yRotation;
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

    }

    void Update()
    {
        float mouseX = sensX * Time.deltaTime * Input.GetAxisRaw("Mouse X");
        float mouseY = sensY * Time.deltaTime * Input.GetAxisRaw("Mouse Y");

        xRotation -= mouseY;
        yRotation += mouseX;

        xRotation = Mathf.Clamp(xRotation, -90, 90);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
        //transform.position = new Vector3(cent.transform.position.x, cent.transform.position.y, cent.transform.position.z);

    }
}
