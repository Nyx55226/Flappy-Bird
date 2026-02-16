using UnityEngine;

public class ostacolimovement : MonoBehaviour
{
    private bool isCount;
    AudioSource a;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isCount = false;
        a = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position=new Vector2(transform.position.x-punteggioscript.velocità*Time.deltaTime, transform.position.y);
        if(transform.position.x < -5f)
        {
            Destroy(gameObject);
        }
        if(transform.position.x <-3f && !isCount)
        {
            punteggioscript.valorePunteggio++;
            isCount = true;
            a.Play();
        }
    }
}
