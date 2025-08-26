using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class hammer : MonoBehaviour
{
    GameObject ground;
    GameObject ScoreCanvas;
    int life;
    public bool new_hammer;
    public int k;
    public int Hammer_life;
    public  MeshRenderer ms;
    public Animator anim;

    public Material hammer_100;
    public Material hammer_90;
    public Material hammer_80;
    public Material hammer_70;
    public Material hammer_60;
    public Material hammer_50;
    public Material hammer_40;
    public Material hammer_30;
    public Material hammer_20;
    public Material hammer_10;



    // Start is called before the first frame update
    void Start()
    {
        anim = gameObject.GetComponent<Animator>();
        ground = GameObject.FindGameObjectsWithTag("ground")[0];
        ScoreCanvas = GameObject.FindGameObjectsWithTag("score_canvas")[0];

        k = ground.GetComponent<boot_maze>().K;

        Hammer_life = 100;
        life = Hammer_life;

        new_hammer = false;

        gameObject.GetComponent<MeshRenderer>().material = hammer_100;
    }

    // Update is called once per frame
    void Update()
    {
        if (new_hammer)
        {
            new_hammer = false;
            New_hammer();
        }    
        if (Input.GetKeyDown(KeyCode.H))
        {
            anim.SetTrigger("hit");
            Hit_Cube();
        }
        
    }

    void Hit_Cube()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 2) && hit.transform.tag == "CUBE")
        {

            //Visible only on Scene Mode
            Debug.DrawLine(ray.origin, hit.point, Color.red, 2.5f);
            //print("Hit Something - " + hit.transform.name);
            //print("Found an object - distance: " + hit.distance);

            hammer_hit();
            hit.transform.GetComponent<cube_s>().hit = true;
        }
    }

    void New_hammer()
    {
        k++;
        ScoreCanvas.transform.Find("Hammer_Panel").Find("Hammers").GetComponent<Text>().text = "Hammers : " + k.ToString();
        if(life == 0)
        {
            life = Hammer_life;
            gameObject.GetComponent<MeshRenderer>().material = hammer_100;
        }
    }

    void hammer_hit()
    {
        life -= 10;


        if(life == 100)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_100;
        }
        else if (life == 90)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_90;
        }
        else if (life == 80)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_80;
        }
        else if (life == 70)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_70;
        }
        else if (life == 60)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_60;
        }
        else if (life == 50)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_50;
        }
        else if (life == 40)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_40;
        }
        else if (life == 30)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_30;
        }
        else if (life == 20)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_20;
        }
        else if (life == 10)
        {
            gameObject.GetComponent<MeshRenderer>().material = hammer_10;
        }
        if (life == 0)
        {
            k--;
            ScoreCanvas.transform.Find("Hammer_Panel").Find("Hammers").GetComponent<Text>().text = "Hammers : " + k.ToString();
            string line = ScoreCanvas.transform.Find("Score_Panel").Find("Score").GetComponent<Text>().text;
            string[] spearator = { "Score : " };
            string score = line.Split(spearator, System.StringSplitOptions.RemoveEmptyEntries)[0];
            int new_score = int.Parse(score);
            new_score -= 50;
            ScoreCanvas.transform.Find("Score_Panel").Find("Score").GetComponent<Text>().text = "Score : " + new_score.ToString();
            if (k == 0)
            {
                gameObject.active = false;
            }
            else
            {
                life = Hammer_life;
                gameObject.GetComponent<MeshRenderer>().material = hammer_100;
            }
        }
    }
}
