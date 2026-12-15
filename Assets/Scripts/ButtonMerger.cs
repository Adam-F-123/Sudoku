using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;


// using System.Collections;
// using System.Collections.Generic;
// using System.Linq;
// using System;
// using Unity.Collections;
// using UnityEditor;


public class ButtonMerger : MonoBehaviour
{
    public static ButtonMerger Instance{get;private set;}
    public BottomLineButtonScript BLBS;
    public GameObject BtLine;
    public bool select = false;
    public byte NumberSelected = 1;
    public byte BottomNumber;
    private int lastDoubSelect = -1;
    private float lastClickTime = 0f;  

    public void Awake()
    {
        Instance = this;
    }
    public static void buttonPressed()
    {
        Debug.Log("Button Pressed");
    }


    public void BottomButtonClick(int SolveNum)
    {
        // float timeSinceLastClick = Time.unscaledTime - lastClickTime;

        if(BottomNumber == (byte)SolveNum)
        {
            BottomNumber = 0;
            select = false;
            SetButtonAlpha(0f, SolveNum-1);
            BLBS.emphasizeSelect(1f,SolveNum);
        }
        else
        {
            select = true;
            BottomNumber = (byte)SolveNum;
            SetButtonAlpha(0.4f, SolveNum-1);
            BLBS.emphasizeSelect(0.4f,SolveNum);
        }

        lastClickTime = Time.unscaledTime;
    }
    private void SetButtonAlpha(float alph, int index)
    {
        if (lastDoubSelect != -1)
        {
            UnityEngine.UI.Image lstImg = BtLine.transform.GetChild(lastDoubSelect).GetComponent<UnityEngine.UI.Image>();
            Color cOld = lstImg.color;
            cOld.a = 0f;
            lstImg.color = cOld;
        }
        UnityEngine.UI.Image newImg = BtLine.transform.GetChild(index).GetComponent<UnityEngine.UI.Image>();
        Color c = newImg.color;
        c.a = alph;
        newImg.color = c;
        lastDoubSelect = index;
    }
}
