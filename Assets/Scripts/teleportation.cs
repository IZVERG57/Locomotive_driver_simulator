using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class teleportation : MonoBehaviour
{
    public GameObject train;
    public GameObject trainend;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (trainend.gameObject.transform.position.z > 79)
        {
            train.transform.position = new Vector3(train.transform.position.x, train.transform.position.y, train.transform.position.z - 200);        
        }

    }
}
