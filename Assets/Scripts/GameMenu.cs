using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameMenu : MonoBehaviour
{
    public GameObject c1, c2;
    int size, val;
    string ch;
    string th = string.Empty;

   
    public void Gameplay()
    {
       // Debug.Log("gmaaepls");
        FindObjectOfType<Audiomanager>().Clicksound();
        c1.SetActive(false);
        c2.SetActive(true);
        if(size == 92)  { FindObjectOfType<Randomgenerate>().Generatequiz(size); FindObjectOfType<Randomgenerate>().Quizgen(); }
        else if(size == 60)  { FindObjectOfType<Randomgenerate>().Generatequiz(size); FindObjectOfType<Randomgenerate>().Quizgen(); }
        else if(size == 37)  { FindObjectOfType<Randomgenerate>().Generatequiz(size); FindObjectOfType<Randomgenerate>().Quizgen(); }
        else if(size == 189) { FindObjectOfType<Randomgenerate>().Generatequiz(size); FindObjectOfType<Randomgenerate>().Quizgen(); }
        else if(size == 152) { FindObjectOfType<Randomgenerate>().Generatequiz(size); FindObjectOfType<Randomgenerate>().Quizgen(); }

        //ch = EventSystem.current.currentSelectedGameObject.name;
        FindObjectOfType<Clips>().Splitting();
        //ChapterName();

    }

    

    public void ChapterName()
    {
        for (int i = 0; i < ch.Length; i++)
        {
            if (char.IsDigit(ch[i]))
            {
                th += ch[i];
            }
        }

        if (th.Length > 0)
        {
            val = int.Parse(th);
           // FindObjectOfType<Progressdata>().ChName(val);
        }
    }

       
    public void Malehc() { size = 92; FindObjectOfType<Firstmenu>().Unlock(size); }

    public void Femalehc() { size = 60; FindObjectOfType<Firstmenu>().Unlock(size); }
    
    public void Singershc() { size = 37; FindObjectOfType<Firstmenu>().Unlock(size); }
    
    public void Allhc() { size = 189; FindObjectOfType<Firstmenu>().Unlock(size); }

    public void MandFhc() { size = 152; FindObjectOfType<Firstmenu>().Unlock(size);}
    



}
