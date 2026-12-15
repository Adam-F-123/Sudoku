using UnityEngine;
using UnityEngine.SceneManagement;

public class BackArrow : MonoBehaviour
{
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
