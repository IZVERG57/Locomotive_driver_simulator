using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class engine : MonoBehaviour
{
    public AudioSource Piw;
    public new Camera camera;
    RaycastHit hit;
    int taps = 0;
    string tegw = "weapon";
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(camera.transform.position, camera.transform.forward,  out hit) && Input.GetKeyDown(KeyCode.F))
        {

            if (hit.transform.tag == "engine" && taps == 0 && tegw == ShowText.weptag)
            {
                move.main++;
                Piw.Play();
                taps++;
            }


        }
    }
}