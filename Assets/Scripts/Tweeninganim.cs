using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class Tweeninganim : MonoBehaviour
{
    public Button rewardbtn;
    public GameObject rew;
    public Image alpha;
    Color col;
   
    int ct = 1, rd;

    private void Start()
    {
        Animate();
        
    }
   

    void Animate()
    {
        col = Getthecolor();
        alpha
            .DOColor(col, 0.5f)
            .OnComplete(Animate);
       
    }
   
    Color Getthecolor()
    {
        return new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
    }

    public void Offre()
    {
        rew.SetActive(false);
        StartCoroutine(Retime());
    }

    public void Onre(int re)
    {
        rd = re;
        if (rd == 1 && ct == 1)
        {
            rew.SetActive(true);
            ct = 2;
        }

    }
    IEnumerator Retime()
    {
        yield return new WaitForSeconds(100f);
            rew.SetActive(true);
    }

}
