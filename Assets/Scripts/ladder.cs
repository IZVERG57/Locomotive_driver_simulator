using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ladder : MonoBehaviour
{
    public GameObject stairs1;
    public GameObject stairs2;
    public GameObject player;
    public KeyCode r = KeyCode.R;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionStay(Collision collision)
    {
        if (Input.GetKeyDown(r) && collision.gameObject.CompareTag("ladder"))
        {
            player.transform.position = new Vector3(collision.gameObject.transform.position.x - 0.5f, collision.gameObject.transform.position.y + 2f, collision.gameObject.transform.position.z);
        }
    }
}
