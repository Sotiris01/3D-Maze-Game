using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEditor;
using UnityEngine.UI;

public class boot_maze : MonoBehaviour
{
    public GameObject redCube;
    public GameObject blueCube;
    public GameObject greenCube;
    public GameObject t1Cube;
    public GameObject t2Cube;
    public GameObject t3Cube;
    public GameObject invisibleCube;
    public GameObject player;
    public GameObject ScoreCanvas;

    GameObject score_canvas;
    GameObject hammer;

    int start_time;
    int current_time;
    string defaulte_path;
    int L = 0;
    int N = 0;
    public int K = 0;
    List<List<List<string>>> levels = new List<List<List<string>>>();

    // Start is called before the first frame update
    void Start()
    {
        findMazeFile();
        CreateMaze();
        hammer = GameObject.FindGameObjectsWithTag("hammer")[0];
        player = GameObject.FindGameObjectsWithTag("Player")[0];
        start_time = System.DateTime.Now.Second;
        current_time = start_time;
    }

    // Update is called once per frame
    void Update()
    {
        int time = System.DateTime.Now.Second;
        if (current_time != time)
        {

            current_time = time;
            string line = score_canvas.transform.Find("Score_Panel").Find("Score").GetComponent<Text>().text;
            string[] spearator = { "Score : " };
            string score = line.Split(spearator, System.StringSplitOptions.RemoveEmptyEntries)[0];
            int new_score = int.Parse(score);
            new_score --;
            score_canvas.transform.Find("Score_Panel").Find("Score").GetComponent<Text>().text = "Score : " + new_score.ToString();
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, 100) && hit.transform.tag == "little_hammer")
            {
                Debug.DrawLine(ray.origin, hit.point, Color.red, 2.5f);

                if (hammer.active == false)
                {
                    hammer.active = true;
                }
                hammer.GetComponent<hammer>().new_hammer = true;

                hit.transform.GetComponent<little_hammer>().hit = true;
               
            }
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            score_canvas.transform.Find("end_game").gameObject.active = true;
            string text = score_canvas.transform.Find("end_game").Find("end").GetComponent<Text>().text;
            score_canvas.transform.Find("end_game").Find("end").GetComponent<Text>().text = text + "0";
            Destroy(player);
            //score_canvas.worldCamera = end_camera;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            int layer = (int)Mathf.Round(player.transform.position.y);
            print("leyer = " + player.transform.position.y);
            if (layer >= L)
            {
                score_canvas.transform.Find("end_game").gameObject.active = true;

                string line = score_canvas.transform.Find("Score_Panel").Find("Score").GetComponent<Text>().text;
                string[] spearator = { "Score : " };
                string score = line.Split(spearator, System.StringSplitOptions.RemoveEmptyEntries)[0];

                string text = score_canvas.transform.Find("end_game").Find("end").GetComponent<Text>().text;

                score_canvas.transform.Find("end_game").Find("end").GetComponent<Text>().text = "YOU WIN \n score: " + score;
                Destroy(player);
                //score_canvas.worldCamera = end_camera;
            }    
        }
    }

    void findMazeFile()
    {
        string path = EditorUtility.OpenFilePanel("Overwrite with maz", "", "maz");
        if (path.Length != 0)
        {
            ReadFile(path);
        }
        else
        {
            defaulte_path = Application.dataPath + "/Boot_Files/file.maz";
            ReadFile(defaulte_path);
        }
    }

    void CreateMaze()
    {
        List<Vector3> player_posision = new List<Vector3>();
        for (int i = 0; i < L; i++)
        {
            for (int j = 0; j < N; j++)
            {
                for (int k = 0; k < N; k++)
                {
                    if (levels[i][j][k] == "R")
                    {
                        Instantiate(redCube, new Vector3(j, i + 1, k), Quaternion.identity);
                    }
                    else if (levels[i][j][k] == "B")
                    {
                        Instantiate(blueCube, new Vector3(j, i + 1, k), Quaternion.identity);
                    }
                    else if (levels[i][j][k] == "G")
                    {
                        Instantiate(greenCube, new Vector3(j, i + 1, k), Quaternion.identity);
                    }
                    else if (levels[i][j][k] == "T1")
                    {
                        Instantiate(t1Cube, new Vector3(j, i + 1, k), Quaternion.identity);
                    }
                    else if (levels[i][j][k] == "T2")
                    {
                        Instantiate(t2Cube, new Vector3(j, i + 1, k), Quaternion.identity);
                    }
                    else if (levels[i][j][k] == "T3")
                    {
                        Instantiate(t3Cube, new Vector3(j, i + 1, k), Quaternion.identity);
                    }
                    else if (i == 0 && levels[i][j][k] == "E")
                    {
                        player_posision.Add(new Vector3(j, i + 1, k));
                    }

                    if (j == 0)
                    {
                        Instantiate(invisibleCube, new Vector3(-1, i + 1, k), Quaternion.identity);
                        if(i == L - 1)
                        {
                            Instantiate(invisibleCube, new Vector3(-1, i + 2, k), Quaternion.identity);
                        }
                    }
                    else if (j == N - 1)
                    {
                        Instantiate(invisibleCube, new Vector3(N, i + 1, k), Quaternion.identity);
                        if (i == L - 1)
                        {
                            Instantiate(invisibleCube, new Vector3(N, i + 2, k), Quaternion.identity);
                        }
                    }
                    if (k == 0)
                    {
                        Instantiate(invisibleCube, new Vector3(j, i + 1, -1), Quaternion.identity);
                        if (i == L - 1)
                        {
                            Instantiate(invisibleCube, new Vector3(j, i + 2, -1), Quaternion.identity);
                        }
                    }
                    else if (k == N - 1)
                    {
                        Instantiate(invisibleCube, new Vector3(j, i + 1, N), Quaternion.identity);
                        if (i == L - 1)
                        {
                            Instantiate(invisibleCube, new Vector3(j, i + 2, N), Quaternion.identity);
                        }
                    }
                }
            }
        }

        

        score_canvas = Instantiate(ScoreCanvas, new Vector3(0,0,0), Quaternion.identity);
        score_canvas.transform.Find("Score_Panel").Find("Score").GetComponent<Text>().text = "Score : "+(N*N).ToString();
        score_canvas.transform.Find("Hammer_Panel").Find("Hammers").GetComponent<Text>().text = "Hammers : "+K.ToString();

        int index = Random.Range(0, player_posision.Count);
        Instantiate(player, player_posision[index], Quaternion.identity);
    }

    void ReadFile(string filePath)
    {
        StreamReader sReader = new StreamReader(filePath);
        
        string line = sReader.ReadLine();
        string[] L_spearator = { "L", " ", "=" };
        string[] strlist = line.Split(L_spearator, System.StringSplitOptions.RemoveEmptyEntries);
        L = int.Parse(strlist[0]);
        print("L = "+L);

        line = sReader.ReadLine();
        string[] N_spearator = { "N", " ", "=" };
        strlist = line.Split(N_spearator, System.StringSplitOptions.RemoveEmptyEntries);
        N = int.Parse(strlist[0]);
        print("N = " + N);

        line = sReader.ReadLine();
        string[] K_spearator = { "K", " ", "=" };
        strlist = line.Split(K_spearator, System.StringSplitOptions.RemoveEmptyEntries);
        K = int.Parse(strlist[0]);
        print("K = " + K);

        for (int l = 0; l <L; l++)
        {
            sReader.ReadLine();
            List<List<string>> l_2 = new List<List<string>>();
            for (int n=0; n<N; n++)
            {
                line = sReader.ReadLine();
                string[] spearator = {" "};
                strlist = line.Split(spearator, System.StringSplitOptions.RemoveEmptyEntries);
                List<string> l_1 = new List<string>();
                foreach (string s in strlist)
                {
                    l_1.Add(s);
                }
                l_2.Add(l_1);
            }
            levels.Add(l_2);
        }
    }
}
