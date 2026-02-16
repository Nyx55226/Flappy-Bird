using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private GameObject LoseBox;
    [SerializeField] private GameObject inGame;
    [SerializeField] private AudioClip[] audioClips;
    private AudioSource a;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        a= GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("pavimento") || collision.gameObject.CompareTag("tubi"))
        {
            Time.timeScale = 0f;
            a.PlayOneShot(audioClips[0]);
            LoseBox.SetActive(true);
            inGame.SetActive(false);
        }
    }


    public void jump()
    {
        a.PlayOneShot(audioClips[1]);
        if (transform.position.y<= 4.380344f)
        rb.linearVelocity = new Vector2(0f, 7f);
    }
}
