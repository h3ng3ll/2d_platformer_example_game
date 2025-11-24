using System;
using UnityEngine;

public class Touch : MonoBehaviour
{
    private Controls player;

    void Start()
    {
        player = FindObjectOfType<Controls>();
        Debug.Log("player is " + player.name);
    }

    public void LeftArrowDown()
    {
        player.moveLeft = true;
        player.moveRight = false;

        Debug.Log("LEFT DOWN");
    }

    public void LeftArrowUp()
    {
        Debug.Log("LeftArrowUP");
        player.moveLeft = false;
    }


    public void RightArrowDown()
    {
        player.moveRight = true;
        player.moveLeft = false;
    }

    public void RightArrowUp()
    {
        player.moveRight = false;
    }
}