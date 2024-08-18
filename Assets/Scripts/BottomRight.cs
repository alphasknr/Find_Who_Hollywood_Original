using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BottomRight : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "options")
        {
           //Debug.Log("BottomRight trigger worked");
            FindObjectOfType<Dropone>().Panelnum(4);

        }

    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "options")
        {
            //Debug.Log("Exiting Bottomright trigger worked");
            FindObjectOfType<Dropone>().Panelnum(10);
        }

    }
}
