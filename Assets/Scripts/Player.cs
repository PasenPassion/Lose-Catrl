using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int row;
    public int col;
    public GameStart game;
    // Start is called before the first frame update

    public void Init(int r, int c, GameStart g)
    {
        row = r;
        col = c;
        game = g;
    }
    // Update is called once per frame
    void Update()
    {

    }

    public void UpdatePos(int r, int c)
    {
        row = r;
        col = c;

    }
    // Start is called before the first frame update
   
}
