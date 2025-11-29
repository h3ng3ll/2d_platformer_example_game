using System;
using UnityEngine;

public class Touch : MonoBehaviour
{
    private Controls player;

    void Start()
    {
        player = FindObjectOfType<Controls>();
    }

    public void LeftArrowDown()
    {
        player.moveLeft = true;
        player.moveRight = false;
        
    }

    public void LeftArrowUp()
    {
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

    public void Jump()
    {
        player.jump = true;
    }
}