using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KabinaTP : MonoBehaviour
{
    public GameObject testtp;
    public GameObject player;
    public GameObject testtp2;
    public KeyCode tpButton = KeyCode.F;
    void Start()
    {
        
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("door") && Input.GetKeyDown(tpButton))
        {
            player.transform.position = testtp.transform.position;
            WarikSound.audiooff = true;
        }
        if (collision.gameObject.CompareTag("door2") && Input.GetKeyDown(tpButton))
        {
            player.transform.position = testtp2.transform.position; 
        }
    }
    void Update()
    {
        
    }
}
