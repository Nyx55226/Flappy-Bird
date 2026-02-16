using TMPro;
using UnityEngine;

public class punteggioscript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI punteggio;
    public static int valorePunteggio;
    public static float velocità;
    void Start()
    {
        valorePunteggio = 0;
        velocità = 0;
    }
    private void Update()
    {
        if(velocità<=10) velocità = (valorePunteggio / 30) + 1;
        punteggio.text = valorePunteggio.ToString();
    }
}
