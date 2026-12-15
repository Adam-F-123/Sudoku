using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using TMPro;
using System;
using Unity.Collections;
using UnityEditor;

public class Sudoku : MonoBehaviour
{
    public static Sudoku Instance;
    private byte[,] Lines = new byte[9,9];
    private byte[,] Completed = new byte[9,9];
    private bool Scanned = false, HiddenPairsUsed = false, NakedPairsUsed = false;
    
    private HashSet<byte>[] Rows = new HashSet<byte>[9];
    private HashSet<byte>[] Columns = new HashSet<byte>[9];
    //private HashSet<byte> UsedPlaces = new HashSet<byte>();
    private HashSet<byte>[,] Boxes = new HashSet<byte>[3,3];
    //for Possibilities
    private HashSet<byte>[] solveRows = new HashSet<byte>[9];
    private HashSet<byte>[] solveColumns = new HashSet<byte>[9];
    private HashSet<byte>[,] solveBoxes = new HashSet<byte>[3,3];
    public HashSet<byte>[,] Possibility = new HashSet<byte>[9,9];
    private byte[,] hiddenSolved = new byte[9,9];
    private GameObject Row;
    private byte overflow;
    private int overflowRecur = 0;
    private GameObject Column;
    public GameObject gridButton;
    private ButtonScript bScript;
    // private byte Value;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        GameObject buttonTemp;
        MakeGrid();
        MakeSolvable();
        Debug.Log(overflowRecur);
        for(byte j = 0; j < 9; j++)
        {
            Row = transform.GetChild(j).GameObject();
            for(byte i = 0; i<9; i++)
            {
                Column = Row.transform.GetChild(i).GameObject();
                TMP_Text textBox = Column.GetComponentInChildren<TMP_Text>();
                //Debug.Log(Value);
                if (Completed[j, i] == 0)
                {
                    buttonTemp = Instantiate(gridButton, Row.transform.GetChild(i));
                    bScript = buttonTemp.GetComponent<ButtonScript>();
                    bScript.Textbox = textBox;
                    bScript.butX = i;
                    bScript.butY = j;
                    continue;
                }
                else
                {
                    
                    textBox.text = Completed[j,i].ToString();
                }
            }
        }
        Debug.Log($"Scanned = {Scanned}, HiddenPairs = {HiddenPairsUsed}, NakedPairs = {NakedPairsUsed}");   
    }

    // Update is called once per frame
    // void Update()
    // {
        
    // }

    void MakeGrid()
    {
        for(byte h=0;h<9;h++)
        {
            Columns[h] = new HashSet<byte>();
            Rows[h] = new HashSet<byte>();
            solveColumns[h] = new HashSet<byte>();
            solveRows[h] = new HashSet<byte>();
        }
        for(byte g = 0; g < 3; g++)
        {
            for(byte h=0;h<3;h++)
            {
                Boxes[g,h] = new HashSet<byte>();
                solveBoxes[g,h] = new HashSet<byte>();
            }
        }
        for(byte g = 0; g < 9; g++)
        {
            for(byte h=0;h<9;h++)
            {
                Possibility[g,h] = new HashSet<byte>();
            }
        }
        for(byte Value=1; Value<10; Value++)
        {
            byte place;
            //Debug.Log($"Row = {j}");
            for(byte i=0; i<9; i++)
            {
                place = (byte)UnityEngine.Random.Range(0,9);
                overflow = 0;
                while (Boxes[i/3,place/3].Contains<byte>(Value)||Columns[place].Contains<byte>(Value)||Lines[i,place]!=0)//UsedPlaces.Contains<byte>(place)||
                {
                    place++;
                    if(place>8) place = 0;
                    overflow++;
                    if(overflow > 10)
                    {
                        Array.Clear(Lines,0,Lines.Length);
                        overflowRecur++;
                        if(overflowRecur > 500)
                        {
                            Debug.Log("Failed to make Sudoku (OverflowRecursionMaxed)");
                            return;
                        }
                        MakeGrid();
                        return;
                    }
                }
                Lines[i,place] = Value;
                Rows[i].Add(Value);
                Columns[place].Add(Value);
                Boxes[i/3,place/3].Add(Value);
            }
        }
    }

    void MakeSolvable()
    {
        int coorX;
        int coorY;
        var usedCoor = new HashSet<(int j, int i)>();
        var unusedCoor = new List<(int j, int i)>();
        for(byte i = 0; i < GameData.startGridsFilled; i++)
        {
            do{
                coorX = UnityEngine.Random.Range(0,9);
                coorY = UnityEngine.Random.Range(0,9);
            }while(usedCoor.Contains((coorY,coorX)));
            usedCoor.Add((coorY,coorX));
            Completed[coorY,coorX] = Lines[coorY,coorX];
            solveBoxes[coorY/3,coorX/3].Add(Lines[coorY,coorX]);
            solveColumns[coorX].Add(Lines[coorY,coorX]);
            solveRows[coorY].Add(Lines[coorY,coorX]);
        }
        for(byte j = 0; j<9; j++)
        {
            for(byte i = 0; i<9; i++)
            {
                if (!usedCoor.Contains((j, i)))
                {
                    unusedCoor.Add((j,i));
                }
            }
        }
        hiddenSolved = (byte[,])Completed.Clone();
        Possibilities();
        //while(Scanning()){}
        while (!Solvable())
        {
            // choose a random space to make visible at start
            if(unusedCoor.Count == 0)
            {
                Debug.Log("Puzzle all filled out, breaking...");
                break;
            }
            int randCoorList = UnityEngine.Random.Range(0, unusedCoor.Count);
            (coorY,coorX) = unusedCoor[randCoorList];
            int noOtherPos = 0;
            if(Possibility[coorY,coorX].Count()==2 && noOtherPos < unusedCoor.Count())
            {
             noOtherPos++;
             Debug.Log(noOtherPos);
             continue;   
            }
            usedCoor.Add((coorY,coorX));
            unusedCoor.RemoveAt(randCoorList);
            if (hiddenSolved[coorY, coorX] != 0) continue;

            //this should try to avoid breaking up hidden Pairs and Naked Pairs
            //come back later and change to only activate if game-mode is medium.


            byte val = Lines[coorY,coorX];
            Completed[coorY, coorX] = val;
            Place(coorY, coorX, val);
            //Reset flags
            Scanned = false;
            HiddenPairsUsed = false;
            NakedPairsUsed = false;
        }
        // for(byte j = 0; j<9; j++)
        // {
        //     for(byte i = 0; i<9; i++)
        //     {
        //         Debug.Log($"({i+1},{j+1} : {string.Join(", ", Possibility[j,i])}");
        //     }
        // }
    }



    private bool Solvable()
    {
        Possibilities();
        byte iTimes = 0;
        while (Scanning()||HiddenPairs()||NakedPairs())
        {
            iTimes++;
            if (iTimes > 100)
            {
                Debug.Log("Scanning Recursed past 100");
                break;
            }
        }
        for(byte j = 0; j<9; j++)
        {
            for(byte i = 0; i<9; i++)
            {
                if (hiddenSolved[j,i]==0)
                {
                    //Debug.Log("Possibility Found");
                    return false;
                }
            }
        }
        return true;
    } 

    private void Possibilities()
    {
        for (int j = 0; j < 9; j++)
        {
            for (int i = 0; i < 9; i++)
            {
                Possibility[j, i].Clear();

                if (hiddenSolved[j, i] != 0)
                {
                    Possibility[j, i].Add(hiddenSolved[j, i]);
                    continue;
                }

                for (byte h = 1; h < 10; h++)
                {
                    if (!solveRows[j].Contains(h) &&
                        !solveColumns[i].Contains(h) &&
                        !solveBoxes[j / 3, i / 3].Contains(h))
                    {
                        Possibility[j, i].Add(h);
                    }
                }
            }
        }
    }
    private void Place(int y, int x, byte h)
    {
        hiddenSolved[y, x] = h;
        solveRows[y].Add(h);
        solveColumns[x].Add(h);
        solveBoxes[y / 3, x / 3].Add(h);

        Possibility[y, x].Clear();
        Possibility[y, x].Add(h);

        // remove h from every peer
        for (int k = 0; k < 9; k++)
        {
            if (k != x) Possibility[y, k].Remove(h);
            if (k != y) Possibility[k, x].Remove(h);
        }
        int by = (y / 3) * 3, bx = (x / 3) * 3;
        for (int r = by; r < by + 3; r++)
            for (int c = bx; c < bx + 3; c++)
                if (r != y || c != x) Possibility[r, c].Remove(h);
    }

    private static readonly List<(int y, int x)[]> Units = BuildUnits();

    private static List<(int y, int x)[]> BuildUnits()
    {
        var units = new List<(int y, int x)[]>();

        for (int u = 0; u < 9; u++)
        {
            var row = new (int y, int x)[9];
            var col = new (int y, int x)[9];
            var box = new (int y, int x)[9];
            int by = (u / 3) * 3, bx = (u % 3) * 3;

            for (int i = 0; i < 9; i++)
            {
                row[i] = (u, i);
                col[i] = (i, u);
                box[i] = (by + i / 3, bx + i % 3);
            }

            units.Add(row);
            units.Add(col);
            units.Add(box);
        }

        return units;
    }

    ////My Code
    // private bool Scanning()
    // {
    //     bool changed = false;

    //     // Naked singles: an empty cell with exactly one candidate
    //     for (int y = 0; y < 9; y++)
    //     {
    //         for (int x = 0; x < 9; x++)
    //         {
    //             if (hiddenSolved[y, x] == 0 && Possibility[y, x].Count == 1)
    //             {
    //                 Place(y, x, Possibility[y, x].First());
    //                 changed = true;
    //             }
    //         }
    //     }

    //     // Hidden singles: within a unit, a digit that fits in only one cell
    //     for (byte h = 1; h < 10; h++)
    //     {
    //         for (int u = 0; u < 9; u++)
    //         {
    //             // row u
    //             if (!solveRows[u].Contains(h))
    //             {
    //                 int count = 0, px = -1;
    //                 for (int x = 0; x < 9; x++)
    //                     if (hiddenSolved[u, x] == 0 && Possibility[u, x].Contains(h)) { count++; px = x; }
    //                 if (count == 1) { Place(u, px, h); changed = true; }
    //             }

    //             // column u
    //             if (!solveColumns[u].Contains(h))
    //             {
    //                 int count = 0, py = -1;
    //                 for (int y = 0; y < 9; y++)
    //                     if (hiddenSolved[y, u] == 0 && Possibility[y, u].Contains(h)) { count++; py = y; }
    //                 if (count == 1) { Place(py, u, h); changed = true; }
    //             }

    //             // box u
    //             int by = (u / 3) * 3, bx = (u % 3) * 3;
    //             if (!solveBoxes[u / 3, u % 3].Contains(h))
    //             {
    //                 int count = 0, py = -1, px = -1;
    //                 for (int r = by; r < by + 3; r++)
    //                     for (int c = bx; c < bx + 3; c++)
    //                         if (hiddenSolved[r, c] == 0 && Possibility[r, c].Contains(h)) { count++; py = r; px = c; }
    //                 if (count == 1) { Place(py, px, h); changed = true; }
    //             }
    //         }
    //     }

    //     if (changed) Scanned = true;
    //     return changed;
    // }
    private bool Scanning()
    {
        bool changed = false;

        // Naked singles: an empty cell with exactly one candidate
        for (int y = 0; y < 9; y++)
        {
            for (int x = 0; x < 9; x++)
            {
                if (hiddenSolved[y, x] == 0 && Possibility[y, x].Count == 1)
                {
                    Place(y, x, Possibility[y, x].First());
                    changed = true;
                }
            }
        }

        // Hidden singles: within a unit, a digit that fits in only one cell
        for (byte h = 1; h < 10; h++)
        {
            for (int n = 0; n < Units.Count; n++)
            {
                // DEBUG NOTE: this guard may be redundant. If Place() removes a placed digit from
                // its peers' candidate sets, a unit that already contains h has no empty cell with
                // h as a candidate, so count below would be 0 and the guard never matters.
                // If hidden singles ever place a duplicate digit or behave strangely, try
                // commenting this line out (or confirm Place() really trims peers) to find out.
                if (UnitHasDigit(n, h)) continue;

                int count = 0, py = -1, px = -1;
                foreach (var (y, x) in Units[n])
                {
                    if (hiddenSolved[y, x] == 0 && Possibility[y, x].Contains(h))
                    {
                        count++;
                        py = y;
                        px = x;
                    }
                }

                if (count == 1)
                {
                    Place(py, px, h);
                    changed = true;
                }
            }
        }

        if (changed) Scanned = true;
        return changed;
    }

        private bool HiddenPairs()
    {
        foreach (var unit in Units)
        {
            // For each digit: bitmask of which unit positions (0-8) hold it as a candidate
            // in an empty cell, how many such cells, and whether it is already placed here.
            var mask = new int[10];
            var count = new int[10];
            var placed = new bool[10];

            for (int i = 0; i < 9; i++)
            {
                var (y, x) = unit[i];
                bool empty = hiddenSolved[y, x] == 0;

                for (byte h = 1; h < 10; h++)
                {
                    if (!Possibility[y, x].Contains(h)) continue;

                    if (empty) { mask[h] |= 1 << i; count[h]++; }
                    else placed[h] = true;
                }
            }

            for (byte h1 = 1; h1 < 9; h1++)
            {
                if (placed[h1] || count[h1] != 2) continue;

                for (byte h2 = (byte)(h1 + 1); h2 < 10; h2++)
                {
                    if (placed[h2] || count[h2] != 2 || mask[h1] != mask[h2]) continue;

                    // Hidden pair found: strip every other candidate from its two cells.
                    bool changed = false;
                    for (int i = 0; i < 9; i++)
                    {
                        if ((mask[h1] & (1 << i)) == 0) continue;

                        var (y, x) = unit[i];
                        byte a = h1, b = h2;
                        if (Possibility[y, x].RemoveWhere(v => v != a && v != b) > 0)
                            changed = true;
                    }

                    if (changed)
                    {
                        HiddenPairsUsed = true;
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private bool NakedPairs()
    {
        foreach (var unit in Units)
        {
            for (int i = 0; i < 8; i++)
            {
                var (y1, x1) = unit[i];
                if (hiddenSolved[y1, x1] != 0 || Possibility[y1, x1].Count != 2) continue;

                for (int j = i + 1; j < 9; j++)
                {
                    var (y2, x2) = unit[j];
                    if (hiddenSolved[y2, x2] != 0 || Possibility[y2, x2].Count != 2) continue;
                    if (!Possibility[y1, x1].SetEquals(Possibility[y2, x2])) continue;

                    // Naked pair found: remove its two digits from every other empty cell in the unit.
                    byte[] pair = Possibility[y1, x1].ToArray();
                    bool changed = false;

                    for (int k = 0; k < 9; k++)
                    {
                        if (k == i || k == j) continue;

                        var (y, x) = unit[k];
                        if (hiddenSolved[y, x] != 0) continue;

                        if (Possibility[y, x].Remove(pair[0])) changed = true;
                        if (Possibility[y, x].Remove(pair[1])) changed = true;
                    }

                    if (changed)
                    {
                        NakedPairsUsed = true;
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private bool UnitHasDigit(int n, byte h)
    {
        int u = n / 3;
        switch (n % 3)
        {
            case 0:  return solveRows[u].Contains(h);
            case 1:  return solveColumns[u].Contains(h);
            default: return solveBoxes[u / 3, u % 3].Contains(h);
        }
    }
}
