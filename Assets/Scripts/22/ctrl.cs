using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class ctrl : MonoBehaviour
{
    public int NumOfCtrl;
    public Transform CtrlPosition;
    List<Vector3> ctrlPositions = new List<Vector3>();
    public Transform Ckey;
    public Transform Vkey;
    public Sprite[] Ckeys;
    public Sprite[] Vkeys;
    public Sprite[] Ctrlkeys;
    Vector3 originScale;

    void Start()
    {
        CtrlPosition = transform.GetChild(0);
        originScale = CtrlPosition.GetChild(0).localScale;
        foreach (Transform child in CtrlPosition)
        {
            ctrlPositions.Add(child.position);
        }
    }
    public void SetNumOfCtrl(int num)
    {
        NumOfCtrl = num;
        for (int i = 3; i >= NumOfCtrl; i--)
        {
            CtrlPosition.GetChild(i).gameObject.SetActive(false);
        }
    }
    public void AddCtrl()
    {
        NumOfCtrl++;
        var ctrlkey = CtrlPosition.GetChild(NumOfCtrl - 1);
        ctrlkey.gameObject.SetActive(true);

        ctrlkey.position = ctrlPositions[NumOfCtrl - 1];
        ctrlkey.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
        ctrlkey.localScale = Vector3.zero;

        float duration = 0.5f;
        ctrlkey.DOScale(originScale, duration);
        ctrlkey.GetComponent<SpriteRenderer>().DOFade(1, duration);
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.C))
        {
            Ckey.GetComponent<SpriteRenderer>().sprite = Ckeys[1];
        }
        else
        {
            Ckey.GetComponent<SpriteRenderer>().sprite = Ckeys[0];
        }

        if (Input.GetKey(KeyCode.V))
        {
            Vkey.GetComponent<SpriteRenderer>().sprite = Vkeys[1];
        }
        else
        {
            Vkey.GetComponent<SpriteRenderer>().sprite = Vkeys[0];
        }

        if (Input.GetKey(KeyCode.LeftControl))
        {
            if (NumOfCtrl > 0)
                CtrlPosition.GetChild(NumOfCtrl - 1).GetComponent<SpriteRenderer>().sprite = Ctrlkeys[1];
            else
                CtrlPosition.GetChild(0).GetComponent<SpriteRenderer>().sprite = Ctrlkeys[1];
        }
        else
        {
            if (NumOfCtrl > 0)
                CtrlPosition.GetChild(NumOfCtrl - 1).GetComponent<SpriteRenderer>().sprite = Ctrlkeys[0];
            else
            {
                CtrlPosition.GetChild(0).GetComponent<SpriteRenderer>().sprite = Ctrlkeys[0];
            }
        }
    }
    public void DeleteCtrl()
    {
        Transform ctrlkey;
        float duration = 1f;
        if (NumOfCtrl > 0)
            ctrlkey = CtrlPosition.GetChild(NumOfCtrl - 1);
        else
            ctrlkey = CtrlPosition.GetChild(0);
        NumOfCtrl--;
        var seq = DOTween.Sequence();
        seq.Append(ctrlkey.DOPath(new Vector3[] { ctrlkey.position, new Vector2(ctrlkey.position.x - 1, ctrlkey.position.y + 1) },
            duration, PathType.CatmullRom, PathMode.Full3D));
        seq.Join(ctrlkey.GetComponent<SpriteRenderer>().DOFade(0, duration));
        seq.Join(ctrlkey.DOScale(0, duration));
        seq.AppendCallback(() =>
        {
            ctrlkey.gameObject.SetActive(false);
        });
    }
}
