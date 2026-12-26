using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class References : MonoBehaviour
{
    public ButtonCanvas button;
    public CannonController cannon;

    public void restartCurrentLevel()
    {
        cannon.noOfBalls = 5;
        button.losePanel.SetActive(false);
        button.hudPanel.SetActive(true);
    }
}
