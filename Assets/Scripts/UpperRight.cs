using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpperRight : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "options")
        {
           // Debug.Log("upperright trigger worked");
            FindObjectOfType<Dropone>().Panelnum(2);

        }

    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "options")
        {
            //Debug.Log("Exiting upperright trigger worked");
            FindObjectOfType<Dropone>().Panelnum(10);
        }

    }
}
