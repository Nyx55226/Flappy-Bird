using UnityEngine;
using UnityEngine.SceneManagement;
public class changeScena : MonoBehaviour
{
    public void home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadSceneAsync(0);
    }
    public void playGame()
    {
        SceneManager.LoadSceneAsync(1);
    }
}
