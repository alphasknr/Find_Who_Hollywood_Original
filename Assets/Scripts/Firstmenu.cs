using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Firstmenu : MonoBehaviour
{
    public TMP_Text retxt;
    public GameObject g1, g2, rate;
    int c1, c2, ul, a, b, c, d, e, f, g, h, rb, ro;

    private void Start()
    {
        g1.SetActive(true);
        g2.SetActive(true);
    }
    public void Lock()
    {
        if (ul == 60) { c1 = 1; }
        else if (ul == 37) { c1 = 2; }
        else if (ul == 152) { c1 = 3; }
        else if (ul == 189) { c1 = 4; }
        FindObjectOfType<Progressdata>().Keypass();
    }
    public void Lock2()
    {
        if (ul == 60) { c2 = 1; }
        else if (ul == 37) { c2 = 2; }
        else if (ul == 152) { c2 = 3; }
        else if (ul == 189) { c2 = 4; }
        FindObjectOfType<Progressdata>().Keypass();
    }
    public void Reunlock()
    {

    }
    public void Locking()
    {
        g1.SetActive(true);
        g2.SetActive(true);
    }
    public void Unlock(int bl)
    {
        ul = bl;
        if (ul == 92)
        {
            g1.SetActive(false);
            g2.SetActive(false);
        }
    }
    public void Unlocking()
    {
        if (ul == 60)
        {
            a = PlayerPrefs.GetInt("u1"); b = PlayerPrefs.GetInt("u2");
            if (c1 == 1 || a == 1) { g1.SetActive(false); PlayerPrefs.SetInt("u1", 1); }
            if (c2 == 1 || b == 1) { g2.SetActive(false); PlayerPrefs.SetInt("u2", 1); }
        }
        else if (ul == 37)
        {
            c = PlayerPrefs.GetInt("u3"); d = PlayerPrefs.GetInt("u4");
            if (c1 == 2 || c == 1) { g1.SetActive(false); PlayerPrefs.SetInt("u3", 1); }
            if (c2 == 2 || d == 1) { g2.SetActive(false); PlayerPrefs.SetInt("u4", 1); }
        }
        else if (ul == 152)
        {
            e = PlayerPrefs.GetInt("u5"); f = PlayerPrefs.GetInt("u6");
            if (c1 == 3 || e == 1) { g1.SetActive(false); PlayerPrefs.SetInt("u5", 1); }
            if (c2 == 3 || f == 1) { g2.SetActive(false); PlayerPrefs.SetInt("u6", 1); }
        }
        else if (ul == 189)
        {
            g = PlayerPrefs.GetInt("u7"); h = PlayerPrefs.GetInt("u8");
            if (c1 == 4 || g == 1) { g1.SetActive(false); PlayerPrefs.SetInt("u7", 1); }
            if (c2 == 4 || h == 1) { g2.SetActive(false); PlayerPrefs.SetInt("u8", 1); }
        }
        else if (ul == 92)
        {
            g1.SetActive(false);
            g2.SetActive(false);
        }
    }

    public void Quiting()
    {
        Application.Quit();
    }

    public void Moreon()
    {
        Application.OpenURL("https://play.google.com/store/apps/dev?id=8008961841447834345");
    }


    public void RewardMenu()
    {
        FindObjectOfType<Admobads>().Addingvid(rb);
    }

    public void Rewarding()
    {
        rb = Random.Range(1, 3);
        if (rb == 1) { retxt.text = "+1000 Coins"; }
        else if (rb == 2) { retxt.text = "+1 Hint"; }
    }
    public void Reset()
    {
        PlayerPrefs.SetInt("ads", 1);
    }
    public void Facebook()
    {
        Application.OpenURL("https://www.facebook.com/alphasmart.online");
    }
    public void Twitter()
    {
        Application.OpenURL("https://twitter.com/AlphaSmart5");
    }
    public void Internet()
    {
        Application.OpenURL("https://linktr.ee/Alpha_Apps_and_Games");
    }
    public void Youtube()
    {
        Application.OpenURL("https://www.youtube.com/channel/UCrfd9ArUbYQWxwSCJVFqb6Q");
    }
    public void Privacypolicy()
    {
        Application.OpenURL("https://sites.google.com/view/alpha-apps-games-privacypolicy/home");
    }
    public void Share()
    {
        FindObjectOfType<ShareAndRate>().OnAndroidTextSharingClick();
    }
    public void Rate()
    {
        Application.OpenURL("https://play.google.com/store/apps/details?id=com.AlphaappsGames.FindWhoHollywood");
    }
    public void Rateopen()
    {
        ro++;
        if (ro == 5) { rate.SetActive(true); ro = 0; }
    }
}
