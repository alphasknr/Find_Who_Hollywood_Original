using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Backbtns : MonoBehaviour
{
    public Button bm, bc, bl, bpl, bsa, bsb, bo, be;
    int b = 0, c = 0, a = 0;

    public void Bchange(int bc)
    {
        b = bc;
        PlayerPrefs.SetInt("backbn", b);
    }
    public void Cchange(int cc)
    {
        c = cc;
    }
    public void Achange(int ac)
    {
        a = ac;
    }

    private void Start()
    {
        b = PlayerPrefs.GetInt("backbn", 0);
        c = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
                b = PlayerPrefs.GetInt("backbn", 0);
            Debug.Log("a" +a+"b"+b+"c"+c);
            if(a == 0)
            {
                b = PlayerPrefs.GetInt("backbn", 0);
                if (b == 0) { Application.Quit(); }
                else if (b == 1) { bc.onClick.Invoke(); b = 0; }
                else if (b == 2) { bm.onClick.Invoke(); b = 0; }
                else if (b == 3) { bl.onClick.Invoke(); b = 1; }
                else if (b == 4) { bpl.onClick.Invoke(); b = 8; }
                else if (b == 5) { bsa.onClick.Invoke(); b = 0; }
                else if (b == 6) { bsb.onClick.Invoke(); b = 7; }
                else if (b == 7) { bo.onClick.Invoke(); b = 4; c = 0; }
                else if (b == 8 && c == 0) { be.onClick.Invoke(); b = 4; }
                else if (b == 8 && c == 1) { be.onClick.Invoke(); b = 7; }
                PlayerPrefs.SetInt("backbn", b);
            }
           else if (a == 2) { bm.onClick.Invoke(); a = 0; }
           else if (a == 3) { bsb.onClick.Invoke(); a = 0; }
        }
    }
}
