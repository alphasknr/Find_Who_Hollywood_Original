using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Dragone : MonoBehaviour,IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
{

 
    private CanvasGroup cg;
    private RectTransform rt;
    int Tvalue = 0;
    int bvalue = 0;
    public CanvasGroup bc1, bc2, bc3, bc4, bc5, bc6;
    


    public void Awake()
    {
        rt = GetComponent<RectTransform>();
        cg = GetComponent<CanvasGroup>();
    }

    private  void Update()
    {
        //Debug.Log("mouse=" + Input.mousePosition);
        //Debug.Log("butn=" + this.transform.position);
        //if (Input.touchCount > 0)
        //{
        //    Touch touch = Input.GetTouch(0);
        //    Debug.Log(touch.position);
        //}
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 dr = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(dr.x, dr.y, 0);
    }

    public void Tvalues(int tv)
    {
        Tvalue = tv;
        //Debug.Log("tvalue is only" + Tvalue);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        cg.alpha = 1f;
        cg.blocksRaycasts = true;
        bc1.blocksRaycasts = true;
        bc2.blocksRaycasts = true;
        bc3.blocksRaycasts = true;
        bc4.blocksRaycasts = true;
        bc5.blocksRaycasts = true;
        bc6.blocksRaycasts = true;

        //Debug.Log("on end bvalue is " + bvalue + "tvalue is "+Tvalue);
    }
    
    

    public void OnBeginDrag(PointerEventData eventData)
    {
      //  Debug.Log(this.gameObject.name);
        cg.alpha = 0.3f;
        cg.blocksRaycasts = false;

        if (this.gameObject.name == "btn 1")
        {
            FindObjectOfType<Dropone>().Optnum(1);
            bvalue = 1;
            bc2.blocksRaycasts = false;
            bc3.blocksRaycasts = false;
            bc4.blocksRaycasts = false;
            bc5.blocksRaycasts = false;
            bc6.blocksRaycasts = false;
        }
        else if (this.gameObject.name == "btn 2")
        {
            FindObjectOfType<Dropone>().Optnum(2);
            bvalue = 2;
            bc1.blocksRaycasts = false;
            bc3.blocksRaycasts = false;
            bc4.blocksRaycasts = false;
            bc5.blocksRaycasts = false;
            bc6.blocksRaycasts = false;
        }
        else if (this.gameObject.name == "btn 3")
        {
            FindObjectOfType<Dropone>().Optnum(3);
            bvalue = 3;
            bc2.blocksRaycasts = false;
            bc1.blocksRaycasts = false;
            bc4.blocksRaycasts = false;
            bc5.blocksRaycasts = false;
            bc6.blocksRaycasts = false;
        }
        else if (this.gameObject.name == "btn 4")
        {
            FindObjectOfType<Dropone>().Optnum(4);
            bvalue = 4;
            bc2.blocksRaycasts = false;
            bc3.blocksRaycasts = false;
            bc1.blocksRaycasts = false;
            bc5.blocksRaycasts = false;
            bc6.blocksRaycasts = false;
        }
        else if (this.gameObject.name == "btn 5")
        {
            FindObjectOfType<Dropone>().Optnum(5);
            bvalue = 5;
            bc6.blocksRaycasts = false;
            bc2.blocksRaycasts = false;
            bc4.blocksRaycasts = false;
            bc3.blocksRaycasts = false;
            bc1.blocksRaycasts = false;
        }
        else if (this.gameObject.name == "btn 6")
        {
            FindObjectOfType<Dropone>().Optnum(6);
            bvalue = 6;
            bc5.blocksRaycasts = false;
            bc2.blocksRaycasts = false;
            bc4.blocksRaycasts = false;
            bc3.blocksRaycasts = false;
            bc1.blocksRaycasts = false;
        }
       
        FindObjectOfType<Droptwo>().Ovalues(bvalue);
        FindObjectOfType<Dropthree>().Ovalues(bvalue);
    }

   

    public void OnPointerDown(PointerEventData eventData)
    {
        FindObjectOfType<Audiomanager>().Dragsound();
        //Debug.Log("pointer down");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
      // Debug.Log("pointer up and released");
    }
}
