using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Randomgenerate : MonoBehaviour
{
    List<int> pl1 = new List<int>();
    List<int> pl2 = new List<int>();
    List<int> pl3 = new List<int>();
    List<int> ebtn = new List<int>();
    List<int> ranpath = new List<int>();
    List<string> eopt = new List<string>();

    public Image[] pic;
    public TMP_Text[] opt;
    public Sprite[] Mceleb, Fceleb, Pceleb, Aceleb, mfCeleb;
    public GameObject btn5, btn6;
    public TMP_Text leevl;

    int p, q, r, z, s, al, nob = 6;
    int rpi, a, c, extralevels, level;
    int i = 0, pg = 0, b = 0;

    private void Awake()
    {
        btn5.SetActive(false);
        btn6.SetActive(false);
        PlayerPrefs.GetInt("m1");
        PlayerPrefs.GetInt("m2");
        PlayerPrefs.GetInt("m3");
        PlayerPrefs.GetInt("p1");
        PlayerPrefs.GetInt("p2");
        PlayerPrefs.GetInt("p3");
        PlayerPrefs.GetInt("f1");
        PlayerPrefs.GetInt("f2");
        PlayerPrefs.GetInt("f3");
        PlayerPrefs.GetInt("mf1");
        PlayerPrefs.GetInt("mf2");
        PlayerPrefs.GetInt("mf3");
        PlayerPrefs.GetInt("a1");
        PlayerPrefs.GetInt("a2");
        PlayerPrefs.GetInt("a3");
    }

    private void Start()
    {
        level = 1;
        leevl.text = level.ToString();
        //Debug.Log(level);
    }

    // Update is called once per frame
    void Update()
    {
        if (level <= 1) { Lvlshow();}
        if (pl3.Count <= 4) { pl3.Clear();  Max(1); }
    }
    public void Max(int val)
    {
        if (val == 1)
        {
            var ir = 0;
            while (pl3.Count >= 1) { pl3.RemoveAt(ir); ir++; }
            for (var j = 0; j < al; j++)
            {
                pl3.Add(j);
            }
        }
       
        
    }
    public void Levelup()
    {
        if(al==92 && z ==1) { level = PlayerPrefs.GetInt("m1"); level += 1; PlayerPrefs.SetInt("m1", level); }
        else if(al==92 && z ==2) { level = PlayerPrefs.GetInt("m2"); level += 1; PlayerPrefs.SetInt("m2", level); }
        else if(al==92 && z ==3) { level = PlayerPrefs.GetInt("m3"); level += 1; PlayerPrefs.SetInt("m3", level); }
        else if(al==60 && z ==1) { level = PlayerPrefs.GetInt("f1"); level += 1; PlayerPrefs.SetInt("f1", level); }
        else if(al==60 && z ==2) { level = PlayerPrefs.GetInt("f2"); level += 1; PlayerPrefs.SetInt("f2", level); }
        else if(al==60 && z ==3) { level = PlayerPrefs.GetInt("f3"); level += 1; PlayerPrefs.SetInt("f3", level); }
        else if(al==37 && z ==1) { level = PlayerPrefs.GetInt("p1"); level += 1; PlayerPrefs.SetInt("p1", level); }
        else if(al==37 && z ==2) { level = PlayerPrefs.GetInt("p2"); level += 1; PlayerPrefs.SetInt("p2", level); }
        else if(al==37 && z ==3) { level = PlayerPrefs.GetInt("p3"); level += 1; PlayerPrefs.SetInt("p3", level); }
        else if(al==189 && z ==1) { level = PlayerPrefs.GetInt("mf1"); level += 1; PlayerPrefs.SetInt("mf1", level); }
        else if(al==189 && z ==2) { level = PlayerPrefs.GetInt("mf2"); level += 1; PlayerPrefs.SetInt("mf2", level); }
        else if(al==189 && z ==3) { level = PlayerPrefs.GetInt("mf3"); level += 1; PlayerPrefs.SetInt("mf3", level); }
        else if(al==152 && z ==1) { level = PlayerPrefs.GetInt("a1"); level += 1; PlayerPrefs.SetInt("a1", level); }
        else if(al==152 && z ==2) { level = PlayerPrefs.GetInt("a2"); level += 1; PlayerPrefs.SetInt("a2", level); }
        else if(al==152 && z ==3) { level = PlayerPrefs.GetInt("a3"); level += 1; PlayerPrefs.SetInt("a3", level); }
        leevl.text = level.ToString();
    }

    
    public void Setno(int sn)
    {
        z = sn;
        //Debug.Log("this ");

        Lvlshow();
        if (sn == 1) { extralevels = 3; nob = 4; }
        if (sn == 2) { extralevels = 4; nob = 5; btn5.SetActive(true); }
        if (sn == 3) { extralevels = 5; nob = 6; btn5.SetActive(true); btn6.SetActive(true); }
        FindObjectOfType<GameMenu>().Gameplay();
    }
    public void Lvlshow()
    {
        if (al == 92 && z == 1) { level = PlayerPrefs.GetInt("m1", 1); }
        else if (al == 92 && z == 2) { level = PlayerPrefs.GetInt("m2", 1); }
        else if (al == 92 && z == 3) { level = PlayerPrefs.GetInt("m3", 1); }
        else if (al == 60 && z == 1) { level = PlayerPrefs.GetInt("f1", 1); }
        else if (al == 60 && z == 2) { level = PlayerPrefs.GetInt("f2", 1); }
        else if (al == 60 && z == 3) { level = PlayerPrefs.GetInt("f3", 1); }
        else if (al == 37 && z == 1) { level = PlayerPrefs.GetInt("p1", 1); }
        else if (al == 37 && z == 2) { level = PlayerPrefs.GetInt("p2", 1); }
        else if (al == 37 && z == 3) { level = PlayerPrefs.GetInt("p3", 1); }
        else if (al == 189 && z == 1) { level = PlayerPrefs.GetInt("mf1", 1); }
        else if (al == 189 && z == 2) { level = PlayerPrefs.GetInt("mf2", 1); }
        else if (al == 189 && z == 3) { level = PlayerPrefs.GetInt("mf3", 1); }
        else if (al == 152 && z == 1) { level = PlayerPrefs.GetInt("a1", 1); }
        else if (al == 152 && z == 2) { level = PlayerPrefs.GetInt("a2", 1); }
        else if (al == 152 && z == 3) { level = PlayerPrefs.GetInt("a3", 1); }
        leevl.text = level.ToString();
    }
    public void Optlist()
    {
            //Debug.Log("optlist");
        for (var bt = 0; bt < nob; bt++)
        {
            pl2.Add(bt);
         //Debug.Log(pl2.Count);
        } 
    }
    

    public void Generatequiz(int ol)
    {
        Optlist();
        //Debug.Log("generateqviz");
        al = ol;
        for (var j = 0; j < al; j++)
        {
            pl3.Add(j);
        }
        Extbutton();
    }
    public void Extbutton()
    {
        ranpath.Clear();
        //Debug.Log("extbutn");
        for (var j = 0; j < al; j++)
        {
            ebtn.Add(j);
            // Debug.Log(ebtn.Count);
            if (al == 92) { eopt.Add(Mceleb[j].name); }
            if (al == 60) { eopt.Add(Fceleb[j].name); }
            if (al == 37) { eopt.Add(Pceleb[j].name); }
            if (al == 152) { eopt.Add(mfCeleb[j].name); }
            if (al == 189) { eopt.Add(Aceleb[j].name); }

        }
        Ivalue();
    }

    
    public void Ivalue()
    {
        //Debug.Log("hi");
        for (var k = 0; k < 4; k++)
        {
            pl1.Add(k);
            ranpath.Add(k);
        //Debug.Log(pl1.Count);
        }
    }
    
    
    public void Quizgen()
    {
        i = 0;
        while (i < 4)
        {
            int tp1 = Random.Range(0, pl1.Count);
            int tp2 = Random.Range(0, pl2.Count);
            int tp3 = Random.Range(0, pl3.Count);
            int tpebtn = Random.Range(0, ebtn.Count);

            p = pl1[tp1];
            q = pl2[tp2];
            r = pl3[tp3];
            s = ebtn[tpebtn];

            pl1.RemoveAt(tp1);
            pl2.RemoveAt(tp2);
            pl3.RemoveAt(tp3);
            ebtn.RemoveAt(tpebtn);

            if (al == 92)       {  pic[p].sprite = Mceleb[r];     opt[q].text = Mceleb[r].name;     eopt.Remove(Mceleb[r].name); }
            else if (al == 60)  {  pic[p].sprite = Fceleb[r];     opt[q].text = Fceleb[r].name;     eopt.Remove(Fceleb[r].name); }
            else if (al == 37)  {  pic[p].sprite = Pceleb[r];     opt[q].text = Pceleb[r].name;     eopt.Remove(Pceleb[r].name); }
            else if (al == 189) {  pic[p].sprite = Aceleb[r];     opt[q].text = Aceleb[r].name;     eopt.Remove(Aceleb[r].name); }
            else if (al == 152) {  pic[p].sprite = mfCeleb[r];    opt[q].text = mfCeleb[r].name;    eopt.Remove(mfCeleb[r].name); }

            i++;
        }
        if (nob == 5)
        {
            int tp2 = Random.Range(0, pl2.Count);
            int tptmp = Random.Range(0, ebtn.Count);
            string xin = eopt[Random.Range(0, eopt.Count)];
            Debug.Log(eopt.Count);
            q = pl2[tp2];
            s = ebtn[tptmp];
            opt[q].text = xin;
            pl2.RemoveAt(tp2);
            ebtn.RemoveAt(tptmp);
            eopt.Remove(xin);
            i++;


        }
        if (nob == 6)
        {
            int tp2 = Random.Range(0, pl2.Count);
            int tptmp = Random.Range(0, ebtn.Count);
            string xin = eopt[Random.Range(0, eopt.Count)];
            Debug.Log(eopt.Count);
            q = pl2[tp2];
            s = ebtn[tptmp];
            opt[q].text = xin;
            pl2.RemoveAt(tp2);
            ebtn.RemoveAt(tptmp);
            eopt.Remove(xin);
            i++;
            tp2 = Random.Range(0, pl2.Count);
            tptmp = Random.Range(0, ebtn.Count);
            xin = eopt[Random.Range(0, eopt.Count)];
            q = pl2[tp2];
            s = ebtn[tptmp];
            pl2.RemoveAt(tp2);
            ebtn.RemoveAt(tptmp);
            opt[q].text = xin;
            eopt.Remove(xin);
            i++;

        }
       
        if (i == nob)
        {
            pl1.Clear(); pl2.Clear(); ebtn.Clear(); Optlist(); Extbutton(); eopt.Clear();
            Debug.Log(eopt.Count);
            for (var j = 0; j < al; j++)
            {
                if (al == 92)  { eopt.Add(Mceleb[j].name); }
                if (al == 60)  { eopt.Add(Fceleb[j].name); }
                if (al == 37)  { eopt.Add(Pceleb[j].name); }
                if (al == 152) { eopt.Add(mfCeleb[j].name); }
                if (al == 189) { eopt.Add(Aceleb[j].name); }
                
            }
            Debug.Log(eopt.Count);
        }
    }
    public void Tutoranim()
    {
        Lvlshow();
        if (level <= 1) { FindObjectOfType<Trailgen>().Tchange(3); Showhint(); }
    }
    public void Rpichange(int f)
    {
        a = f;
        ranpath.Remove(a);
    }

    public void Showhint()
    {
        rpi = Random.Range(0, ranpath.Count);
        a = ranpath[rpi];

        if (a == 0) { c = 9; Pathway(); }
        else if (a == 1) { c = 13; Pathway(); }
        else if (a == 2) { c = 5; Pathway(); }
        else if (a == 3) { c = 1; Pathway(); }
    }

    public void Pathway()
    {
        while (pg < nob)
        {
            if (pic[a].sprite.name == opt[b].text) { FindObjectOfType<Trailgen>().Hinton(a, b); pg = 0; b = 0; break; }
            if (pg == extralevels) { pg = 0; b = 0; break; }
            b++; c++; pg++;
        }
    }

    public void Backoff()
    {
        pl1.Clear(); pl2.Clear(); ebtn.Clear(); pl3.Clear(); ranpath.Clear(); eopt.Clear();
        btn5.SetActive(false);
        btn6.SetActive(false);
        FindObjectOfType<Dropone>().Backing();
        FindObjectOfType<Bscale>().RescaleButtns();
        FindObjectOfType<Trailgen>().Tclear(1);
        FindObjectOfType<Firstmenu>().Locking();
        SceneManager.LoadScene(1);
        PlayerPrefs.SetInt("Back", 1);

    }

    public void Rebuyload()
    {
        SceneManager.LoadScene(0);
    }

}

