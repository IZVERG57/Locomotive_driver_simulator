using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ventile : MonoBehaviour
{
    public AudioSource Piw;
    public new Camera camera;
    RaycastHit hit;
    int taps = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit) && Input.GetKeyDown(KeyCode.F))
        {

            if (hit.transform.tag == "ventile" && taps == 0 )
            {
                move.main++;
                Piw.Play();
                taps++;

            }


        }     }
}
