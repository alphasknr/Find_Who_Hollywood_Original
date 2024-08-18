using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using System.Linq.Expressions;

public class Progressdata : MonoBehaviour
{
    public TMP_Text lvl, coins, coins2, lifeline, timer, Fcoins, Wcoins, hint, hint2;
    public Image fill, hearfill;
    private ParticleSystem pars;

    int l = 1, c, m, h, sc = 0, dc, oc, kains, hnt, lbc;
    float count, t = 0f;
    bool letcount = false, hf = true, tanim = false, canim = false, banim = false;
    public Slider slidecount;
    public GameObject failed, handle, ps, hearts, winning;
    public Text Doopcoins;
    string scoins;
    
    private void Awake()
    {
        PlayerPrefs.GetInt("koins");
        PlayerPrefs.GetInt("hint",5);
        PlayerPrefs.GetInt("lecoins");
    }

    // Start is called before the first frame update
    void Start()
    {
        kains = PlayerPrefs.GetInt("koins");
        hnt = PlayerPrefs.GetInt("hint",5);
        lbc = PlayerPrefs.GetInt("lecoins");
        hint.text = hnt.ToString();
        hint2.text = hnt.ToString();
        coins.text = kains.ToString();
        coins2.text = kains.ToString();
        c = kains;
        hearfill.fillAmount = 1f;
        pars = ps.GetComponent<ParticleSystem>();

       // Debug.Log("number of hints" + hnt);
        FindObjectOfType<Randomgenerate>().Lvlshow();
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log(kains+"nw"+c);
        if (canim)
        {
            dc += 1;
            c += 1;
            coins.text = c.ToString();
            coins2.text = c.ToString();
            if (dc == oc) { canim = false; dc = 0; oc = 0; }
        }
        if (banim)
        {
            dc -= 1;
            c -= 1;
            coins.text = c.ToString();
            coins2.text = c.ToString();
            if (dc == oc) { banim = false; dc = 0; oc = 0; }
        }
        if (tanim == true)
        {
            Wcoins.text = Doopcoins.text;
            Fcoins.text = Doopcoins.text;
            if(Wcoins.text == scoins) { tanim = false;  }
        }
        if (hearfill.fillAmount < 0.1f && hf == true)
        {
            scoins = sc.ToString();
           // failed.SetActive(true);
            Doopcoins.DOText(scoins, 5f, true, ScrambleMode.Numerals);
            tanim = true;
            hf = false;
        }

        if (letcount == true)
        {
            count -= Time.deltaTime;
            timer.text = count.ToString("0");
            slidecount.value = count/10;
            var gone = Color.green;
            var rone = Color.red;
            t += Time.deltaTime/5;
            fill.material.color = Color.Lerp(Color.green, Color.red, t);

            if (count < 5)
            {
                timer.color = Color.red;
            }
            if (count <= 0)
            {
                letcount = false;
                failed.SetActive(true);
                handle.SetActive(false);
                //FindObjectOfType<Clips>().Timeups();
            }
        }
        PlayerPrefs.SetInt("koins", c);
        PlayerPrefs.SetInt("lecoins", lbc);
    }
    public void Lchange(int lc)
    {
        l = lc;
    }

    public void Heartfill(int hf)
    {
        h = hf;
        if (h == 1)      { hearfill.fillAmount -= 0.2f; }
        else if (h == 3) {  hearfill.fillAmount = 1f; letcount = false;        hearts.SetActive(true); }
        else if (h == 4) {  count = 10.0f; fill.material.color = Color.green;  handle.SetActive(true); }
    }


    public void Lcount()
    {
        if (h == 4)
        {
            if (letcount == true) { letcount = false; }
            else if (letcount == false) { letcount = true; }
        }
    }

    public void Lvlincrease()
    {
        l++;
        if (l > 100)
        {
            ps.SetActive(true);
            pars.Play();
            StartCoroutine(StopPs());
            l = 0;
            oc = 100;
            sc += 100;
            lbc += 100;
            scoins = sc.ToString();
            Doopcoins.text = "1";
            Doopcoins.DOText(scoins, 5f, true, ScrambleMode.Numerals);
            winning.SetActive(true);
            letcount = false;
            tanim = true;
            canim = true;
            StartCoroutine(StopPs());
            PlayerPrefs.SetInt("koins", c);
            PlayerPrefs.SetInt("lecoins", lbc);
        }
        else
        {
            oc = 100;
            sc += 100;
            lbc += 100;
            canim = true;
            coins.text = c.ToString();
            coins2.text = c.ToString();
            FindObjectOfType<Randomgenerate>().Levelup();
          
            if (h < 4) { if (l % 2 == 0) { hearfill.fillAmount += 0.2f; } }
            else if (h == 4) { count = 10.0f; letcount = true; }
            PlayerPrefs.SetInt("koins", c);
            PlayerPrefs.SetInt("lecoins", lbc);
        }
        if (l > 0 && l % 3 == 0)
        {
            try{ FindObjectOfType<Admobads>().ShowInterstitialAd(); }
            catch{}
        }
    }
    public void Playpar()
    {
        if (l%5 == 0)
        {
            ps.SetActive(true);
            pars.Play();
            StartCoroutine(StopPs());
        }
    }

    IEnumerator StopPs()
    {
        yield return new WaitForSeconds(5f);
        ps.SetActive(false);
    }
    public void Coinschange(int mny)
    {
        m = mny;
        FindObjectOfType<Clips>().CoinsAnime(m);
        hf = true;

        if (m == 0)
        {
            sc += 25;
            oc = 25;
            lbc += 25;
            canim = true;
        }
        else if (m == 1)
        {
            sc -= 20;
            oc = -20;
            banim = true;
        }
    }
    public void Keypass()
    {
        if (c >= 5000)
        {
            Addcoins(3);
        }
    }
    public void Addcoins(int ac)
    {
        if (ac == 1)
        {
            c += 100;
            lbc += 100;
            coins.text = c.ToString();
            coins2.text = c.ToString();
            PlayerPrefs.SetInt("koins", c);
            PlayerPrefs.SetInt("lecoins", lbc);
        }
        else if (ac == 2)
        {
            c += 1000;
            lbc += 1000;
            coins.text = c.ToString();
            coins2.text = c.ToString();
            PlayerPrefs.SetInt("koins", c);
            PlayerPrefs.SetInt("lecoins", lbc);
        }
        else if (ac == 3)
        {
            c -= 5000;
            coins.text = c.ToString();
            coins2.text = c.ToString();
            PlayerPrefs.SetInt("koins", c);
            FindObjectOfType<Firstmenu>().Unlocking();
        }
    }
    public void Hintstart()
    {
        if (hnt <= 0) { FindObjectOfType<Clips>().Shopopen(); FindObjectOfType<Backbtns>().Achange(3); }
        if (hnt > 0) { Addhints(1); FindObjectOfType<Randomgenerate>().Showhint(); }
    }

    public void Addhints(int clue)
    {
        if (clue == 1)
        {
            hnt -= 1;
            hint.text = hnt.ToString();
            hint2.text = hnt.ToString();
            PlayerPrefs.SetInt("hint", hnt);
        }
        else if (clue == 2)
        {
            hnt += 1;
            hint.text = hnt.ToString();
            hint2.text = hnt.ToString();
            PlayerPrefs.SetInt("hint", hnt);
        }
        else if (clue == 3)
        {
            hnt += 10;
            hint.text = hnt.ToString();
            hint2.text = hnt.ToString();
            PlayerPrefs.SetInt("hint", hnt);
        }
        
    }

    public void Retrievecoins(int rc)
    {
        lbc = PlayerPrefs.GetInt("lecoins");
        lbc += rc;
        PlayerPrefs.SetInt("lecoins", lbc);
    }
    public void ChName(int ch)
    {
    }
}
