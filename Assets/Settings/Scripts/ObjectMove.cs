using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    public float amountToMoveX;
    public float speed;

    private float currentPosX;
    private float initialPosX;

    private bool facing;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentPosX = gameObject.transform.position.x;
        initialPosX = currentPosX;
        facing = true;
    }

        /// <summary>
        ///  Moving current object in range of [amountToMoveX]
        /// </summary>
    void Update()
    {
        currentPosX = gameObject.transform.position.x;
        if (
            facing  &&
            currentPosX < initialPosX - amountToMoveX
        )
        {
            facing = false;
        }

        if (
            !facing  &&
            currentPosX > initialPosX  + amountToMoveX 
        )
        {
            facing = true;
        }

        if (!facing)
        {
            transform.Translate(
                Vector2.right * speed * Time.deltaTime
            );
        }
        else if (facing)
        {
            transform.Translate(
                Vector2.left * speed * Time.deltaTime
            );
        }
    }
        
        
}