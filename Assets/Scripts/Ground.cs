using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Ground : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerEnterHandler
{
    //0¿Õ°×1ÆÕÍ¨4ËéÁÑ
    public int index;
    public int row;
    public int col;
    public GameStart game;
    // Start is called before the first frame update
    void Start()
    {

    }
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
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!game.isCopy)
        {
            game.GetPasteGrid(new Vector2Int(row, col));
            game.selected = true;
        }
        //else
        //{
        //    Vector3 startPos = pos;
        //    startPos.z = 0;
        //    game.GetCopyGrid(new Vector2Int(row, col),startPos);
        //}
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (/*game.isCopy &&*/ !game.isDrag)
        {
            game.HideShadow();
            game.isDrag = true;
            var pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0;
            game.UpdateDragPos(true, pos, new Vector2Int(row, col));
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        //if(game.isDrag)
        //{
        //    var pos= Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //    pos.z = 0;
        //    game.UpdateDragPos(false, pos,new Vector2Int(row, col));
        //}
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        //if(game.isDrag)
        //{
        //    game.isDrag = false;
        //    var pos= Camera.main.ScreenToWorldPoint(Input.mousePosition);
        //    pos.z = 0;
        //    game.UpdateDragPos(false, pos,new Vector2Int(row, col));
        //    game.selected = true;
        //}
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (game.isDrag)
        {
            var pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0;
            game.UpdateDragPos(false, pos, new Vector2Int(row, col));
        }
    }
}
