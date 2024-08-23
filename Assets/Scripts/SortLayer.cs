using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class SortLayer : MonoBehaviour/*, IBeginDragHandler, IDragHandler, IEndDragHandler*/
{
    SpriteRenderer spriteRenderer;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

    }

    // Update is called once per frame
    void Update()
    {
        // 根据物体的位置计算sorting order
        float sortingOrder = transform.position.y * 100-transform.position.x * 90;

        // 设置sorting order
        spriteRenderer.sortingOrder = Mathf.RoundToInt(sortingOrder) * -1;
    }
}
