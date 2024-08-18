using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpperLeft : MonoBehaviour
{

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "options")
        {
           // Debug.Log("upperleft trigger worked");
            FindObjectOfType<Dropone>().Panelnum(1);

        }

    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "options")
        {
           // Debug.Log("Exiting upperleft trigger worked");
            FindObjectOfType<Dropone>().Panelnum(10);
        }

    }



}
