using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterSound : MonoBehaviour
{
    public AudioSource Au;

    public static bool AuOff = false;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (AuOff)
        {
            Au.Play();
            AuOff = false;
        }
    }

}
