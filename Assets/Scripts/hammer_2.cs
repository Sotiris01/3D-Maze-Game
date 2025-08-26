using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hammer_2 : MonoBehaviour
{

    public MeshRenderer ms;
    public GameObject dad_hammer;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.GetComponent<MeshRenderer>().material = dad_hammer.GetComponent<MeshRenderer>().material;
        if(dad_hammer.active == false)
        {
            gameObject.active = false;
        }
        else
        {
            gameObject.active = true;
        }
    }
}
