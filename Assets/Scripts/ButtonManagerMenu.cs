using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManagerMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ActivateMenuButton(int numFill)
    {
        GameData.startGridsFilled = (byte)numFill;
        Debug.Log("Activated");
        SceneManager.LoadScene("MainGameLoop");
    }
}
