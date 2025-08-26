using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class little_hammer_2 : MonoBehaviour
{
    public bool hit;
    public GameObject dad_hammer;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hit)
        {
            Destroy(dad_hammer);
        }
    }
}
