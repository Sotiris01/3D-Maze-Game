using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fragments_s : MonoBehaviour
{
    float timeLeft;
    public Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        timeLeft = Random.Range(0.5f, 2.0f);
        transform.position += new Vector3(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));
        rb.AddForce(Random.Range(-200, 200), Random.Range(-300, 300), Random.Range(-200, 200));
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft < 0)
        {
            Destroy(gameObject);
        }
    }
}
