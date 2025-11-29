using System.Collections;
using UnityEngine;

public class Hazard : MonoBehaviour
{
    private Controls player;

    public Transform start;
    public GameObject explode;

    void Start()
    {
        player = FindObjectOfType<Controls>();
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            StartCoroutine(
                respawndelay()
            );
        }
    }

    public IEnumerator respawndelay()
    {
        player.enabled = false;
        player.GetComponent<Renderer>().enabled = false;

        Transform instance = Instantiate(
            explode.transform,
            player.transform.position,
            player.transform.rotation
        );

        var renderer = instance.GetComponent<ParticleSystemRenderer>();
        renderer.sortingLayerName = "ForegroundFX";
        renderer.sortingOrder = 10;


        yield return new WaitForSeconds(
            2
        );
        player.transform.position = start.position;
        player.GetComponent<Renderer>().enabled = true;
        player.enabled = true;

        Destroy(
            instance.gameObject
        );
    }
}