using UnityEngine;

public class ostacoliscript : MonoBehaviour
{
    [SerializeField] private GameObject[] ostacoli;
    private int r;
    private Vector2 spawn;
    private float spawnTime;
    private float time;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnTime = 0;
        time = 4f;
    }

    // Update is called once per frame
    void Update()
    {
        generatorOstacoli();
    }

    public void generatorOstacoli()
    {
        spawnTime += Time.deltaTime;
        if (spawnTime >= time)
        {
            r = Random.Range(0, ostacoli.Length);
            switch (r)
            {
                case 0:
                    spawn = new Vector2(7, Random.Range(-1f,3.5f));
                    time = 4f;
                    break;
                case 1:
                    spawn = new Vector2(7, Random.Range(-1.5f, 3.5f));
                    time = 4f;
                    break;
                case 2:
                    spawn = new Vector2(7, Random.Range(-1.5f, 3.5f));
                    time = 4f;
                    break;
                case 3:
                    spawn = new Vector2(7, Random.Range(-1.5f, 3.5f));
                    time = 4f;
                    break;
                case 4:
                    spawn = new Vector2(7, Random.Range(-1.5f, 3f));
                    time = 8f;
                    break;
                case 5:
                    spawn = new Vector2(7, Random.Range(1.7f, 2.2f));
                    time = 4f;
                    break;
                case 6:
                    spawn = new Vector2(7, Random.Range(1f, 1.5f));
                    time = 4f;
                    break;
                case 7:
                    spawn = new Vector2(7, Random.Range(1.7f, 2.2f));
                    time = 4f;
                    break;
                case 8:
                    spawn = new Vector2(7, Random.Range(1f, 1.5f));
                    time = 4f;
                    break;
            }
            Instantiate(ostacoli[r],spawn,Quaternion.identity);
            spawnTime = 0f;
        }
    }
}
