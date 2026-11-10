using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonScript : MonoBehaviour
{
    private Button button;
    public TMP_Text Textbox;
    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(buttonPressed);
        }
        
    }
    public void buttonPressed()
    {
        Debug.Log("Button Pressed");
        //Textbox = transform.GetComponentInChildren<TMP_Text>();
        if (ButtonMerger.Instance.BottomNumber != 0)
        {
            Textbox.color = Color.blue;
            Textbox.alpha = 1f;
            Textbox.text = ButtonMerger.Instance.BottomNumber.ToString();

        }
    }
}
