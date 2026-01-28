using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{
    public AudioSource Piw;
    public new Camera camera;
    RaycastHit hit;
    public static int main = 0;
    int taps = 0;
    public GameObject text;
    public GameObject button;
    public int rx;
    public int ry;
    public int rz;
    public GameObject train;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit) && Input.GetKeyDown(KeyCode.F))
        {

            if (hit.transform.tag == "bam" && taps == 0)
            {
                if (main < 4)
                {
                    Destroy(Instantiate(text, new Vector3(button.transform.position.x, button.transform.position.y + 2, button.transform.position.z), button.transform.rotation * Quaternion.Euler(rx, ry, rz)), 10.0f);
                }
                else if (main == 4)
                {
                    Piw.Play();
                    InvokeRepeating("Moving", 0, 0.01f);
                    taps++;

                    
                }
            }
        }
    }
    void Moving()
    {
        train.transform.position = new Vector3(train.transform.position.x, train.transform.position.y, train.transform.position.z + 0.1f);
    }
}
