using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Instruct : MonoBehaviour
{

    public TMP_Text instruction;


    public void INstructing()
    {
        var i = Random.Range(1, 10);
        if (i == 1) { instruction.text = "You get random level each time you play"; }
        if (i == 2) { instruction.text = "You get random level each time you play"; }
        else if (i == 3) { instruction.text = "The levels will never end"; }
        else if (i == 4) { instruction.text = "You lose 20 Coins if you are wrong"; }
        else if (i == 4) { instruction.text = "You win 25 Coins if you are correct "; }
        else if (i == 6) { instruction.text = "You win 100 Coins when you go to next level "; }
        else if (i == 7) { instruction.text = "Share the game with your friends and Help us... "; }
        else if (i == 8) { instruction.text = "Share the game with your friends and Help us... "; }
        else if (i == 9) { instruction.text = "Get Coins and Hints by watching Ads or Buy them "; }
    }
   
}
