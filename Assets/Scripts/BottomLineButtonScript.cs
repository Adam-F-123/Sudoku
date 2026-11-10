using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;
//using UnityEngine.EventSystems;

public class BottomLineButtonScript : MonoBehaviour , IDeselectHandler
{
    [SerializeField] byte BottomNumber;
    public GameObject GridObject;
    // public void OnSelect(BaseEventData eventData)
    // {
    //     if (!ButtonMerger.Instance.DoubleSelect)
    //     {
    //         emphasizeSelect(0.5f, BottomNumber);
    //     }
    // }

    public void OnDeselect(BaseEventData eventData)
    {
        if (!ButtonMerger.Instance.DoubleSelect)
        {
            emphasizeSelect(1f, BottomNumber);
        }
    }
//     private void Awake()
//     {
//         button = GetComponent<Button>();
//         if (button != null)
//         {
//             button.onClick.AddListener(BottomButtonClick);
//             SetButtonAlpha(0f);
//         }
        
        
//     }
//     public void BottomButtonClick()
//     {
//         float timeSinceLastClick = Time.unscaledTime - lastClickTime;

//         if(timeSinceLastClick <= 0.4f)
//         {

//             Debug.Log("Button was double-clicked!");
//             SetButtonAlpha(1f);
//             DoubleMode = true;
//         }
//         else
//         {
//             if (DoubleMode)
//             {
//                 SetButtonAlpha(0f);
//                 DoubleMode = false;
//             }
//             Debug.Log("Single Click");

//         }

//         lastClickTime = Time.unscaledTime;
//     }

//     private void SetButtonAlpha(float alph)
//     {
//         Image buttonImage = button.image;
//         Color curCol = button.image.color;
//         buttonImage.color = new Color(curCol.r,curCol.g,curCol.b,alph);
//     }

    public void emphasizeSelect(float alph, int emphNum)
    {
        GameObject Row;
        GameObject Column;
        for(byte j = 0; j < 9; j++)
        {
            Row = GridObject.transform.GetChild(j).GameObject();
            for(byte i = 0; i<9; i++)
            {
                Column = Row.transform.GetChild(i).GameObject();
                TMP_Text textBox = Column.GetComponentInChildren<TMP_Text>();
                //Debug.Log(Value);
                if (textBox.text != emphNum.ToString())
                {
                    textBox.alpha = alph;
                }
                else
                {
                    textBox.alpha = 1f;
                }
            }
        }
    }
}
