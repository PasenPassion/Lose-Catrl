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
        AudioManager.Instance.PlaySfx("click");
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
    public void GameOver(Vector3 position, bool isWin, int level)
    {
        var sequence = DOTween.Sequence();
        sequence.AppendCallback(() =>
        {
            transform.gameObject.SetActive(true);
            transform.position = position;
            transform.GetComponent<Animator>().SetTrigger("isEnd");

        });
        sequence.AppendInterval(1.5f);

        sequence.OnComplete(() =>
        {
            if (isWin)
            {
                if (level < 22)
                    SceneManager.LoadScene(level + 2);
                else
                    SceneManager.LoadScene(0);
            }
            else
                SceneManager.LoadScene(level + 1);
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
    public void ExitGame()
    {
        AudioManager.Instance.PlaySfx("click");
#if UNITY_EDITOR
        //如果是在编辑器环境下
        UnityEditor.EditorApplication.isPlaying = false;
#else
     //在打包出来的环境下
    Application.Quit();
#endif
    }
    public void RePlay()
    {
        AudioManager.Instance.PlaySfx("click");
        var pos = GameObject.FindGameObjectWithTag("Player").transform.position;
        var level = SceneManager.GetActiveScene().buildIndex - 1;
        GameOver(pos, false, level);
    }

}
