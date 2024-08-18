 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class Dropone : MonoBehaviour, IDropHandler
{
    public RectTransform[] img, btn;
    public GameObject[] options, cvar;
    public Image[] picy;
    public TMP_Text[] names;
    private Sprite[] picx;
    int nopanel, opt, nxt = 0, ip = 0, ov = 1;
  
    
    private void Awake()
    { 
        picx = new Sprite[4];
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        if (nxt == 4 && ov < 100)
        {
            FindObjectOfType<Audiomanager>().Winsound2();
            nxt = 0;
            ov++;
            FindObjectOfType<Progressdata>().Lcount();
            FindObjectOfType<Randomgenerate>().Levelup();
            StartCoroutine(Nxtlvl());
        }
        else if (nxt == 4 && ov > 10)
        {
            //FindObjectOfType<Progressdata>().Lvlincrease();
        }
    }

    IEnumerator Nxtlvl()
    {
        FindObjectOfType<Clips>().Nextanime();
        FindObjectOfType<Progressdata>().Playpar();
        yield return new WaitForSeconds(3);
        
       // FindObjectOfType<Randomgenerate>().Ivalue();
            //Debug.Log("test2");
        FindObjectOfType<Progressdata>().Lvlincrease();
        FindObjectOfType<Firstmenu>().Rateopen();
           // Debug.Log("test3");
        FindObjectOfType<Bscale>().RescaleButtns();
          //  Debug.Log("test1");
        FindObjectOfType<Randomgenerate>(). Quizgen();
        Backing(); // Debug.Log("test5");
    }
    public void Backing()
    {
        nxt = 0;
        for (var i = 0; i < 4; i++)
        {
            cvar[i].SetActive(false);
            img[i].sizeDelta = new Vector2(140, 148);
        }
        for (var i = 0; i < 6; i++)
        {
            var btcol = btn[i].GetComponentInParent<Image>();
            btcol.color = Color.white;
        }
        options[0].transform.localPosition = new Vector3(-142, -298);
        options[1].transform.localPosition = new Vector3(161, -298);
        options[2].transform.localPosition = new Vector3(-143, -417);
        options[3].transform.localPosition = new Vector3(161, -417);
        options[4].transform.localPosition = new Vector3(-143, -538);
        options[5].transform.localPosition = new Vector3(161, -538);
    }

    public void OnDrop(PointerEventData eventData)
    {
        for (var i = 0; i < 4; i++)
        {
            picx[i] = picy[i].sprite;
        }

        if (opt != 0)
        {
            if (nopanel == 1)
            {
                if (picx[0].name == names[opt - 1].text) { Matchone(opt - 1); } else { Buttonpos(); Error(); }
            }
            else if (nopanel == 2)
            {
                if (picx[1].name == names[opt - 1].text) { Matchtwo(opt - 1); } else { Buttonpos(); Error(); }
            }
            else if (nopanel == 3)
            {
                if (picx[2].name == names[opt - 1].text) { Matchthree(opt - 1); } else { Buttonpos(); Error(); }
            }
            else if (nopanel == 4)
            {
                if (picx[3].name == names[opt - 1].text) { Matchfour(opt - 1); } else { Buttonpos(); Error(); }
            }
            else if (nopanel == 10 || nopanel == 0) { Buttonpos(); }
        }
    }

    public void Error()
    {
        FindObjectOfType<Audiomanager>().Errorsound();
    }

    public void Matchone(int ma)
    {
        //Debug.Log(names[ma].text + "compared");
        FindObjectOfType<Audiomanager>().Dropsound();
        FindObjectOfType<Trailgen>().Tclear(1);
        options[ma].transform.localPosition = new Vector3(-222, 167);
        btn[ma].transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        var btcol = btn[ma].GetComponentInParent<Image>();
        btcol.color = Color.green;
        FindObjectOfType<Randomgenerate>().Rpichange(0);
        Aftmatch();
       //Debug.Log(names[ma].text + "compared");
    }

    public void Matchtwo(int mb)
    {
     //Debug.Log(names[mb].text + "compared");
        FindObjectOfType<Audiomanager>().Dropsound();
        FindObjectOfType<Trailgen>().Tclear(1);
        options[mb].transform.localPosition = new Vector3(247, 167);
        btn[mb].transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        var btcol = btn[mb].GetComponentInParent<Image>();
        btcol.color = Color.green;
        FindObjectOfType<Randomgenerate>().Rpichange(1);
        Aftmatch();
    }
    public void Matchthree(int mc)
    {
     //Debug.Log(names[mc].text + "compared");
        FindObjectOfType<Audiomanager>().Dropsound();
        FindObjectOfType<Trailgen>().Tclear(1);
        options[mc].transform.localPosition = new Vector3(-220, -67);
        btn[mc].transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        var btcol = btn[mc].GetComponentInParent<Image>();
        btcol.color = Color.green;
        FindObjectOfType<Randomgenerate>().Rpichange(2);
        Aftmatch();
    }
    public void Matchfour(int md)
    {
     //Debug.Log(names[md].text + "compared");
        FindObjectOfType<Audiomanager>().Dropsound();
        FindObjectOfType<Trailgen>().Tclear(1);
        options[md].transform.localPosition = new Vector3(245, -67);
        btn[md].transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        var btcol = btn[md].GetComponentInParent<Image>();
        btcol.color = Color.green;
        FindObjectOfType<Randomgenerate>().Rpichange(3);
        Aftmatch();
    }
    public void Aftmatch()
    {
        FindObjectOfType<Audiomanager>().Winsound1();
        cvar[nopanel-1].SetActive(true);
        img[nopanel - 1].sizeDelta = new Vector2(75, 75);
        FindObjectOfType<Progressdata>().Coinschange(0);
       // if (nxt < 4 && ip == 1) { }
        ///Debug.Log( "compared");
        nxt++;
    }
    public void Iapath()
    {
        if (ip == 0) { ip = 1; }
        else if (ip == 1) { ip = 0; }
    }
    public void Buttonpos()
    {
        var btcol = btn[opt-1].GetComponentInParent<Image>();
        btcol.color = Color.red;
        FindObjectOfType<Progressdata>().Coinschange(1);
        FindObjectOfType<Progressdata>().Heartfill(1);
        StartCoroutine(Wrongcolor());
    }

    IEnumerator Wrongcolor()
    {
        yield return new WaitForSeconds(0.3f);

        if (opt == 1)
        {
            options[0].transform.localPosition = new Vector3(-142, -298);
        }
        else if (opt == 2)
        {
            options[1].transform.localPosition = new Vector3(161, -298);
        }
        else if (opt == 3)
        {
            options[2].transform.localPosition = new Vector3(-143, -417);
        }
        else if (opt == 4)
        {
            options[3].transform.localPosition = new Vector3(161, -417);
        }
        else if (opt == 5)
        {
            options[4].transform.localPosition = new Vector3(-143, -538);
        }
        else if (opt == 6)
        {
            options[5].transform.localPosition = new Vector3(161, -538);
        }

        yield return new WaitForSeconds(0.3f);

        var btcol = btn[opt-1].GetComponentInParent<Image>();
        btcol.color = Color.white;
    }

    public void Panelnum(int pn)
    {
        nopanel = pn;
    }

    public void Optnum(int on)
    {
        opt = on;
    }

}
