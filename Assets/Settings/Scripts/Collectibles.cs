using System;
using UnityEngine;

public class Collactibles : MonoBehaviour
{
    private Controls player;

    public AudioSource bling;
    
    void Start()
    {
        player = FindObjectOfType<Controls>();
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            Destroy(
                gameObject
                );
            bling.Play();
            player.apples++;
        }
    }
}
