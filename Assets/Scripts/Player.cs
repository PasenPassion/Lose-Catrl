using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int row;
    public int col;
    public GameStart game;

    public void Init(int r, int c, GameStart g)
    {
        row = r;
        col = c;
        game = g;
    }
   

    public void UpdatePos(int r, int c)
    {
        row = r;
        col = c;

    }
   
}
