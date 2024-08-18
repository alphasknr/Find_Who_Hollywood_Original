using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Bscale : MonoBehaviour
{
    public RectTransform[] bscale;
    private  Vector3[] sizx ;
    //public Button ba, bb, bc, bd, be, bf, bg, bh, bi, bj;

    private void Awake()
    {
        sizx = new Vector3[6];

    }

    // Start is called before the first frame update
    void Start()
    {
        
        for(var i = 0; i < 6; i++)
        {
            sizx[i] = bscale[i].transform.localScale;
        }
        
    }

    public void RescaleButtns()
    {

        //Debug.Log("test4");

        for (var i = 0; i < 6; i++)
        {
            bscale[i].transform.localScale = sizx[i];
          
        }
       
    }

}
