using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Trailgen : MonoBehaviour
{
    public GameObject[] options, photos;
    public GameObject path, tut;
    public TrailRenderer ptrail;
    public int speed;
    bool hint = false, bhint = false, tutorial = false, toff = false;
    private Transform orgin;
    int a, b = 0, t = 0, btn, tbt = 1;
    float wait = 1f;

    private void Awake()
    {
        ptrail.Clear();
    }

    private void Start()
    {
        orgin = GetComponent<Transform>();
    }
    private void Update()
    {
        if (hint == true)
        {
            path.transform.position = Vector2.MoveTowards(path.transform.position, photos[a].transform.position, speed * Time.deltaTime);
            path.transform.Rotate(0f, 0f, 20f);
           // StartCoroutine(ChanHint(1));
        }
        if (bhint == true)
        {
           // Debug.Log("010");
            path.transform.position = Vector2.MoveTowards(path.transform.position, orgin.transform.position, speed * Time.deltaTime);
           // StartCoroutine(ChanHint(2));
        }
        if(tutorial == true && tbt == 1)
        {
            tut.transform.position = Vector2.MoveTowards(tut.transform.position, photos[a].transform.position, speed * Time.deltaTime);
        }
        if (tutorial == false && tbt == 1)
        {
            tut.transform.position = Vector2.MoveTowards(tut.transform.position, photos[a].transform.position, speed * Time.deltaTime);
        }

    }
    IEnumerator ChanHint(int hc)
    {
        yield return new WaitForSeconds(5f);
        if (hc == 1) { bhint = true; hint = false; }
        else if (hc == 2) { hint = true; bhint = false; }
        
    }
    public void Tchange(int sd)
    {
        t = sd;
    }

    public void Hinton(int ph, int bt )
    {
        //Debug.Log("3");
        if (t == 0)
        {
            path.transform.position = options[bt].transform.position;
            orgin.position = options[bt].transform.position;
            a = ph;
            hint = true;
            path.SetActive(true);
            StartCoroutine(Hintoff());
        }else
        {
            a = ph;
            btn = bt;
            orgin.position = options[bt].transform.position;
            StartCoroutine(Tutoff());
        }
        
    }
    IEnumerator Tutoff()
    {
        yield return new WaitForSeconds(wait);
        tut.SetActive(true);

        while (toff == false)
        {
            tut.transform.position = options[btn].transform.position;
            tutorial = true;
            wait = 3f;
            yield return new WaitForSeconds(wait);
            tut.transform.position = orgin.transform.position;
            tutorial = false;
            yield return new WaitForSeconds(wait);

        }

        tut.SetActive(false);
        t = 0;
    }
    IEnumerator Hintoff()
    {
        //Debug.Log("2");
        yield return new WaitForSeconds(10);

        if (b == 0)
        {
            //Debug.Log("4");
            ptrail.Clear();
            hint = false;
            path.SetActive(false);
            ptrail.Clear();
        }
    }

    public void Tclear(int hc)
    {
        toff = true;
        tut.SetActive(false);
        tbt = 2;
        b = hc;
        if (b == 1)
        {
            //Debug.Log("1");
            ptrail.Clear();
            hint = false;
            path.SetActive(false);
            ptrail.Clear();
        }
    }


}
