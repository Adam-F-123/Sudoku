using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ButtonScript : MonoBehaviour
{
    private Button button;
    public TMP_Text Textbox;
    public int butX;
    public int butY;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(ButtonPressed);
        }
        
        
    }
    public void ButtonPressed()
    {
        byte value = ButtonMerger.Instance.BottomNumber;
        //Debug.Log(value);
        if (value != 0)
        {
            if (CheckSolution(value))
            {
                Textbox.color = Color.blue;
                Textbox.alpha = 1f;
                Textbox.text = value.ToString();
                Textbox.SetText("{0}",value);
                Destroy(gameObject);
            }
            else
            {
                Textbox.color = Color.red;
                Textbox.alpha = 1f;
                Textbox.text = value.ToString();
                Textbox.SetText("{0}",value);
            }
            

        }
    }

    private bool CheckSolution(byte value)
    {
        Debug.Log($"{butX},{butY} = {Sudoku.Instance.Possibility[butY,butX]}");
        if (Sudoku.Instance.Possibility[butY,butX].Contains(value))
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
