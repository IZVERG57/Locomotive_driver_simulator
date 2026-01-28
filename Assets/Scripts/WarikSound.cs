using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

public class WarikSound : MonoBehaviour
{
    public AudioSource Piw;
    public static bool audiooff;
    public new  Camera camera;
    public float distance = 15f;
    public int taps = 2;
    RaycastHit hit;

    void Start()
    {
        
        
        
    }

    // Update is called once per frame
    void Update()
    {

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit ) && Input.GetKeyDown(KeyCode.F))
        {
           
            if (hit.transform.tag == "radio" && taps == 2)

            {
            taps = 0;
            Piw.Play();
            Piw.loop = true;
            Piw.volume = 1;
            }
            if (hit.transform.tag == "radio" && taps == 0)

            {
                taps++;
                Piw.loop = true;
                Piw.volume = 1;
            }
            else if (hit.transform.tag == "radio" && taps != 0)
            {
                taps = 0;
                Piw.volume = 0;
            }
        }
    }
}
