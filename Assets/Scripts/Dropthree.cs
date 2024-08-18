using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Dropthree : MonoBehaviour, IDropHandler
{
    int ovalue;
    public GameObject b1, b2, b3, b4, b5, b6;

    public void OnDrop(PointerEventData eventData)
    {
       //Debug.Log("hello drop 3 is working " + ovalue);

        FindObjectOfType<Audiomanager>().Noterror();
        if (ovalue == 1)
        {
           // Debug.Log("reset b1");
            b1.transform.localPosition = new Vector3(-143, -298);
        }
        else if (ovalue == 2)
        {
            b2.transform.localPosition = new Vector3(161, -298);
        }
        else if (ovalue == 3)
        {
            b3.transform.localPosition = new Vector3(-143, -417);
        }
        else if (ovalue == 4)
        {
            b4.transform.localPosition = new Vector3(161, -417);
        }
        else if (ovalue == 5)
        {
            b5.transform.localPosition = new Vector3(-143, -538);
        }
        else if (ovalue == 6)
        {
            b6.transform.localPosition = new Vector3(161, -538);
        }
    }

    public void Ovalues(int sn)
    {
        ovalue = sn;
       // Debug.Log(ovalue+"  dropthree");
    }

}
