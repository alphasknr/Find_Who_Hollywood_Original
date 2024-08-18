using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gamecanvases : MonoBehaviour
{
    public GameObject c1, c2, m1, m2, m3;
    public Canvas ca2;
    public float pd;
    int rl;
    public Animator cm;

    private void Awake()
    {
        c1.SetActive(true);
        c2.SetActive(false);
        
    }

    // Start is called before the first frame update
    void Start()
    {
        rl = PlayerPrefs.GetInt("Back");
        if (rl == 1) { Reload(); PlayerPrefs.SetInt("Back", 0); }
        ca2.planeDistance = pd;
    }

    public void Planechange(float  spd)
    {
        ca2.planeDistance = spd;
    }

    public void Reload()
    {
        m2.SetActive(true);
        m1.SetActive(false);
        m3.SetActive(false);
        FindObjectOfType<Audiomanager>().Fxaudio();
        cm.Play("menu2");
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
