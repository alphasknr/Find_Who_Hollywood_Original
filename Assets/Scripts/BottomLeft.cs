using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BottomLeft : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "options")
        {
            //Debug.Log("Bottomleft trigger worked");
            FindObjectOfType<Dropone>().Panelnum(3);

        }

    }
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "options")
        {
            // Debug.Log("Exiting Bottomleft trigger worked");
            FindObjectOfType<Dropone>().Panelnum(10);
        }

    }
}
