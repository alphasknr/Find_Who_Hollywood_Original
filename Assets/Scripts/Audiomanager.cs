using System;
using UnityEngine;
using System.Collections;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Audiomanager : MonoBehaviour
{
    public Sound[] sounds;
    public static Audiomanager instance;

    int m, s;
    public Image msc, snd, msc1, snd1;
    public Color c1, c2;


    void Awake()
    {

        //if (instance == null)
        //    instance = this;
        //else
        //{
        //    Destroy(gameObject);
        //    return;
        //}
        //DontDestroyOnLoad(gameObject);

        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
           
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;
        }
    }
    private void Start()
    {
        m = PlayerPrefs.GetInt("moosic",1);
        s = PlayerPrefs.GetInt("sownd",1);

       
        if (m == 1) { UnMute("music"); msc.color = c1; msc1.color = c1; m = 0; }
        else if (m == 0) { Mute("music"); msc.color = c2; msc1.color = c2; m = 1; }
        if (s == 1) { Sfxon(); snd.color = c1; snd1.color = c1; s = 0; }
        else if (s == 0) { Sfxoff(); snd.color = c2; snd1.color = c2; s = 1; }

        Musicplay();
    }
    public void Fxaudio()
    {
        m = PlayerPrefs.GetInt("moosic",1);
        s = PlayerPrefs.GetInt("sownd",1);


        if (m == 1) { UnMute("music"); msc.color = c1; msc1.color = c1; m = 0; }
        else if (m == 0) { Mute("music"); msc.color = c2; msc1.color = c2; m = 1; }
        if (s == 1) { Sfxon(); snd.color = c1; snd1.color = c1; s = 0; }
        else if (s == 0) { Sfxoff(); snd.color = c2; snd1.color = c2; s = 1; }

        Musicplay();
    }
    public void Cmusic()
    {
        if (m == 1) { UnMute("music"); m = 0; PlayerPrefs.SetInt("moosic", 1); msc.color = c1; msc1.color = c1; }
        else { Mute("music"); m = 1; PlayerPrefs.SetInt("moosic", 0); msc.color = c2; msc1.color = c2; }
       // Debug.Log("hien"+m);
    }

    public void Csound()
    {
        if (s == 1) { Sfxon();  s = 0; PlayerPrefs.SetInt("sownd", 1);   snd.color = c1; snd1.color = c1;}
        else { Sfxoff();  s = 1; PlayerPrefs.SetInt("sownd", 0);   snd.color = c2; snd1.color = c2;}
       // Debug.Log("hient"+s);
    }
    public void Musicplay()
    {
        Play("music");
    }
    public void Clicksound()
    {
        Play("clicksound");
    }
    public void Dragsound()
    {
        Play("dragsound");
    }
    public void Dropsound()
    {
        Play("dropsound");
    }
    public void Errorsound()
    {
        Play("error");
    }
    public void Winsound1()
    {
        Play("win1");
    }
    public void Winsound2()
    {
        StartCoroutine(Nlev());
    }
    IEnumerator Nlev()
    {
        yield return new WaitForSeconds(1.2f);
        Play("win2");
    }

    public void Noterror()
    {
        Play("noterror");
    }

    public void Stopmusic()
    {
        Stop("music");
    }
    public void Musicoff()
    {
        Mute("music");
    }
    
    public void Sfxoff()
    {
        Mute("clicksound");
        Mute("dragsound");
        Mute("dropsound");
        Mute("error");
        Mute("noterror");
        Mute("win1");
        Mute("win2");
        //Debug.Log("offfffff");
    }
    public void Sfxon()
    {
        UnMute("clicksound");
        UnMute("dragsound");
        UnMute("dropsound");
        UnMute("error");
        UnMute("noterror");
        UnMute("win1");
        UnMute("win2");
        //Debug.Log("offfffff");
    }
   
    public void Play(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);
        if(s==null)
        {
            Debug.Log("Sound:" + name + "not found on game");
            return;
        }

        s.source.Play();
    }

    public void Stop(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.Stop();
    }
   
    public void Mute(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.mute = true;
    }
    public void UnMute(string name)
    {
        Sound s = System.Array.Find(sounds, Sound => Sound.name == name);

        s.source.mute = false;
    }

}


