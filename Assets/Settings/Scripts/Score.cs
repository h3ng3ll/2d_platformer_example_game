using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    public Text text;

    public Controls player;
    
    void Start()
    {
        if (text == null) text = GetComponent<Text>();
        if (player == null) player = FindObjectOfType<Controls>();

                
    }

    void Update()
    {
        text.text = "Apples: " + player.apples;
    }
}
