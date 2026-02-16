using UnityEngine;

public class movementT : MonoBehaviour
{
    Vector2 startPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position = (transform.position.x <= -3.43f) ?
            startPosition :
            new Vector2(transform.position.x - punteggioscript.velocità * Time.deltaTime, transform.position.y);
    }
}
