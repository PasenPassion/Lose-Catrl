using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class crtl : MonoBehaviour
{
    public int NumofCrtl;
    public Transform CrtlPosition;
    public Transform CPosition;
    public Transform VPosition;
    private bool KeyDownCtrl;
    GameObject objup;
    GameObject objdown;
    GameObject cup;
    GameObject cdown;
    GameObject vup;
    GameObject vdown;
    /*public GameObject objectToSpawn; // 要生成的物体预制体
    public Transform spawnPoint;*/
    // Start is called before the first frame update
    void Start()
    {
        /*Spawn();*/
        
        GenerateCrtl();
        GenerateCandV();
    }

    // Update is called once per frame
    void Update()
    {
        ChangeKey();
        DestroyCtrl();
    }


    
    public void GenerateCrtl()
    {
        objup = Resources.Load<GameObject>("Crtl/CTRL（浅色）_0");
        objdown = Resources.Load<GameObject>("Crtl/CTRL（深色）_0");
        objup = Instantiate(objup, CrtlPosition);
        objdown = Instantiate(objdown, CrtlPosition);
        objdown.SetActive(false);

    }

    public void GenerateCandV()
    {
        cup = Resources.Load<GameObject>("Crtl/C（浅色）_0");
        cdown = Resources.Load<GameObject>("Crtl/C（深色）_0");
        vup = Resources.Load<GameObject>("Crtl/V（浅色）_0");
        vdown = Resources.Load<GameObject>("Crtl/V（深色）_0");
        cup = Instantiate(cup, CPosition);
        cdown = Instantiate(cdown, CPosition);
        cdown.SetActive(false);
        vup = Instantiate(vup, VPosition);
        vdown = Instantiate(vdown, VPosition);
        vdown.SetActive(false);
        /*objup = Instantiate(objup, CrtlPosition);
        objdown = Instantiate(objdown, CrtlPosition);
        objdown.SetActive(false);*/

    }


    public void ChangeKey()
    {
        
        if (Input.GetKey(KeyCode.LeftControl))
        {
            objup.SetActive(false);
            objdown.SetActive(true);
            KeyDownCtrl = true;
            if(KeyDownCtrl)
            {
                if (Input.GetKeyDown(KeyCode.C))
                {
                    cup.SetActive(false);
                    cdown.SetActive(true);
                    KeyDownCtrl = false;
                }
                if(Input.GetKeyUp(KeyCode.C))
                {
                    cup.SetActive(true);
                    cdown.SetActive(false);
                    KeyDownCtrl = false;
                }
                if (Input.GetKeyDown(KeyCode.V))
                {
                    vup.SetActive(false);
                    vdown.SetActive(true);
                    KeyDownCtrl = false;
                }
                if (Input.GetKeyUp(KeyCode.V))
                {
                    vup.SetActive(true);
                    vdown.SetActive(false);
                    KeyDownCtrl = false;
                }
            }

        }
        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            KeyDownCtrl = false;
            objup.SetActive(true);
            objdown.SetActive(false);
            cup.SetActive(true);
            cdown.SetActive(false);
            vup.SetActive(true);
            vdown.SetActive(false);
        }
    }



    public void DestroyCtrl()
    {
        //if(NumofCrtl <= 0)
        //{
        //    objup.SetActive(false);
        //    objdown.SetActive(false);
        //}
    }
}
