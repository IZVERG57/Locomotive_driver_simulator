using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public  new GameObject camera;
    public float distance = 15f;
    GameObject currentWeapon;
    bool canPickUp;
    string godd;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) PickUp();
        if (Input.GetKeyDown(KeyCode.Q)) Drop();
    }
    void PickUp()
    {
        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit))
        {
            if (hit.transform.tag == "weapon" || hit.transform.tag == "god" || hit.transform.tag == "water" || hit.transform.tag == "oil")
            {
                if (canPickUp) Drop();

                currentWeapon = hit.transform.gameObject;
                currentWeapon.GetComponent<Rigidbody>().isKinematic = true;
                currentWeapon.transform.parent = transform;
                currentWeapon.transform.localPosition = Vector3.zero;
                currentWeapon.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
                godd = currentWeapon.tag;
                ShowText.weptag = godd;
                
                canPickUp = true;
            }
        if (godd == "god")
        {
            InvokeRepeating("God", 0, 0.1f);
        }
        } 
    }
    void God()
    {
        PlayerController.readyToJump = true;
    }
    void Drop()
    {
        currentWeapon.transform.parent = null;
        currentWeapon.GetComponent<Rigidbody>().isKinematic=false;
        canPickUp = false;
        currentWeapon = null;
        godd = null;
    }
}
