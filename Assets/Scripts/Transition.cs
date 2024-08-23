using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class Transition : MonoBehaviour
{
    public bool isStartScene;
    // Start is called before the first frame update
    void Start()
    {
        if (isStartScene)
        {
            gameObject.SetActive(false);
        }
    }
    public void EnterLevel()
    {
        var sequence = DOTween.Sequence();
        sequence.AppendCallback(() =>
        {
            transform.gameObject.SetActive(true);
            transform.position = Vector3.zero;
            transform.GetComponent<Animator>().SetTrigger("isEnd");

        });
        sequence.AppendInterval(1.5f);

        sequence.OnComplete(() =>
        {
            SceneManager.LoadScene(1);
        });
    }
    public void GameOver(Vector3 position,bool isWin,int level)
    {
        var sequence=DOTween.Sequence();
        sequence.AppendCallback(() =>
        {
                transform.gameObject.SetActive(true);
                transform.position = position;
                transform.GetComponent<Animator>().SetTrigger("isEnd");
            
        });
        sequence.AppendInterval(1.5f);

        sequence.OnComplete(() =>
        {
            if(isWin)
            {
                if (level < 5)
                    SceneManager.LoadScene(level + 1);
                else
                    SceneManager.LoadScene(0);
            }
            else
                SceneManager.LoadScene(level);
        });
    }
    public void GameStart(Vector3 position)
    {
        transform.position = position;
        transform.GetComponent<Animator>().SetTrigger("isStart");
        var sequence = DOTween.Sequence();
        sequence.SetDelay(1.6f);
        sequence.OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }
    public void Click()
    {
        AudioManager.Instance.PlaySfx("click");
    }
    //public void RePlay()
    //{
    //    var sequence = DOTween.Sequence();
    //    sequence.AppendCallback(() =>
    //    {
    //        transform.gameObject.SetActive(true);
    //        transform.position = position;
    //        transform.GetComponent<Animator>().SetTrigger("isEnd");

    //    });
    //    sequence.AppendInterval(1.5f);

    //}
}
