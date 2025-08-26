using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class cube_s : MonoBehaviour
{
    public int life;
    public bool hit;
    public GameObject fragments;
    public GameObject little_hammer;
    int fragments_num;

    // Start is called before the first frame update
    void Start()
    {
        life = 3;
        hit = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (hit)
        {
            life--;
            hit = false;
            if(life == 0)
            {
                auto_destroy();
            }
        }
    }

    void auto_destroy()
    {
        fragments_num = (int)Mathf.Round(Random.Range(4.0f, 8.0f));
        if(fragments_num <= 6)
        {
            Instantiate(little_hammer, transform.position, Quaternion.identity);
        }
        for(int i=0; i<fragments_num; i++)
        {
            GameObject G = Instantiate(fragments, transform.position, Quaternion.identity);
            G.transform.GetComponent<MeshRenderer>().material = transform.GetComponent<MeshRenderer>().material;
        }
        Destroy(gameObject);
    }
}
