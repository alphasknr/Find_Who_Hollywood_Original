using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clips : MonoBehaviour
{
    public Animator timeup, options, nxtp, isplit, smedia, shop;

    //public Animation splits;
    int a = 0, x = 0, s = 0;

    public void Timeups()
    {
        StartCoroutine(Timeup());
    }
     
    public void Splitting()
    {
        isplit.Play("imagesplit");
      //  Debug.Log("hi");
    }

    IEnumerator Timeup()
    {
        timeup.Play("time over");
        yield return new WaitForSeconds(1);
        timeup.Play("time ver1");
     //Debug.Log("his");
    }

    public void OptionsAnime()
    {
        FindObjectOfType<Audiomanager>().Clicksound();
        if (a==0) { options.Play("options"); a = 1; }
        else  if(a==1) { options.Play("options close"); a = 0; }
        
    }

    public void CoinsAnime(int cnum)
    {
        x = cnum;
        if(x==0) { options.Play("add coins");  }
        else  if(x==1) { options.Play("less coins"); }

    }
    public void Nextanime()
    {
        StartCoroutine(Splitagain());
    }

    IEnumerator Splitagain()
    {
        nxtp.Play("next load");
        yield return new WaitForSeconds(3f);
        isplit.Play("imagesplit");
    }

    public void Socialmedia()
    {
        if (s == 1) { smedia.Play("social2"); s = 0; }
        if (s == 0) { smedia.Play("social1"); s = 1; }
    }

    public void Shopopen()
    {
        shop.Play("shop1");
    }
}
