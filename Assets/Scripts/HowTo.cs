using UnityEngine;
using UnityEngine.SceneManagement;

public class HowTo : MonoBehaviour
{
    public void GoToGame()
    {
        SceneManager.LoadScene("Gameplay");
    }
}
