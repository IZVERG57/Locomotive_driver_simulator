using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowText : MonoBehaviour
{
    public GameObject button;
    public GameObject text1;
    public GameObject text2;
    public KeyCode F = KeyCode.F;
    public int time;
    public int num = 0;
    public bool trigger;
    public int rx;
    public int ry;
    public int rz;
    public int px;
    public int py;
    public int pz;
    public static string weptag;
    public string tagw;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (trigger && Input.GetKeyDown(F) && num == 0 && tagw == weptag) 
        {
             Destroy(Instantiate(text1, new Vector3(button.transform.position.x + px, button.transform.position.y + py, button.transform.position.z + pz), button.transform.rotation * Quaternion.Euler(rx, ry, rz)), 5.0f);
            num ++;
            time = 0;
            WaterSound.AuOff = true;
            trigger = false;
            move.main++;
        }
        else if (trigger && Input.GetKeyDown(F) && num != 0 && time > 1500)
        {
             Destroy(Instantiate(text2, new Vector3(button.transform.position.x + px, button.transform.position.y + py, button.transform.position.z + pz), button.transform.rotation * Quaternion.Euler(rx, ry, rz)), 10.0f);
            time = 0;
        }
        time++;
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("equipment"))
        { 
            trigger = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("equipment"))
        {
            trigger = false;
        }
    }
}
