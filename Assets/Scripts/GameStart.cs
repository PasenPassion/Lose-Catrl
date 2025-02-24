using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering;

public class Map
{
    public int row;
    public int col;
    public int[,] data;
    Vector2Int startPos;
    Vector2Int endPos;
    List<Vector2Int> CtrlPos;
    //终点路径
    public List<Vector2Int> path;
    bool isConnected;
    bool[,] visited;
    public Map(TextAsset maptxt)
    {
        string[] lines = maptxt.text.Split('\n');
        row = lines.Length;
        col = lines[0].Length - 1;
        data = new int[row, col];
        path = new List<Vector2Int>();
        CtrlPos = new List<Vector2Int>();
        Generate(maptxt);
    }
    //生成地图
    void Generate(TextAsset maptxt)
    {
        //从txt文件中读入
        string[] lines = maptxt.text.Split('\n');
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                data[i, j] = lines[i][j] - '0';
                if (data[i, j] == 2)
                    startPos = new Vector2Int(i, j);
                else if (data[i, j] == 3)
                    endPos = new Vector2Int(i, j);
                else if (data[i, j] == 5)
                    CtrlPos.Add(new Vector2Int(i, j));
            }
        }
    }
    public void UpdateStartPos(Vector2Int pos)
    {
        //更新起始点的位置(ctrl点)
        data[startPos.x, startPos.y] = 1;
        CtrlPos.Remove(pos);
        data[pos.x, pos.y] = 2;
        startPos = pos;
    }
    public Vector2Int SetStartPos()
    {
        //设置起始点的位置
        data[startPos.x, startPos.y] = 2;
        return startPos;
    }
    public Vector2Int SetEndPos()
    {
        //设置终点的位置
        data[endPos.x, endPos.y] = 3;
        return endPos;
    }
    public List<Vector2Int> SetCtrlPos()
    {
        //设置ctrl地块的位置
        foreach (var pos in CtrlPos)
        {
            data[pos.x, pos.y] = 5;
        }
        return CtrlPos;

    }
    public List<Vector2Int> GetBrokenPos()
    {
        List<Vector2Int> brokenPos = new List<Vector2Int>();
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                if (data[i, j] == 4)
                    brokenPos.Add(new Vector2Int(i, j));
            }
        }
        return brokenPos;

    }
    public void SetBrokenPos(List<Vector2Int> brokenPos)
    {
        //设置坏掉的格子
        foreach (var pos in brokenPos)
        {
            data[pos.x, pos.y] = 4;
        }
    }
    #region
    ////获取玩家位置(起始点)
    //public int[] GetPlayerPos()
    //{
    //    int[] pos = new int[2];
    //    for (int i = 0; i < row; i++)
    //    {
    //        for (int j = 0; j < col; j++)
    //        {
    //            if (data[i, j] == 2)
    //            {
    //                pos = new int[2] { i, j };
    //            }

    //        }
    //    }
    //    return pos;
    //}
    #endregion
    //判断是否成功连通
    public bool IsConnected()
    {
        isConnected = false;
        path.Clear();
        visited = new bool[row, col];
        //开始递归
        DFS(startPos);
        if (!isConnected)
        {
            path.Clear();
        }
        return isConnected;
    }
    //深度优先搜索（递归）
    public void DFS(Vector2Int currentPos)
    {
        visited[currentPos.x, currentPos.y] = true;
        path.Add(currentPos);
        if (currentPos == endPos || CtrlPos.Contains(currentPos))
        {
            isConnected = true;
            path.Add(currentPos);
            return;
        }
        List<Vector2Int> neighbours = GetNeighbors(currentPos);
        foreach (var neighbour in neighbours)
        {
            if (!visited[neighbour.x, neighbour.y])
            {
                //结束递归
                if (isConnected)
                    return;
                DFS(neighbour);
            }
        }
        if (!isConnected)
            path.Remove(currentPos);
    }
    public void SimplifyPath()
    {
        //简化路径
        List<Vector2Int> newPath = new List<Vector2Int>();
        newPath.Add(path[0]);
        int lastIndex = 0;
        while (lastIndex < path.Count - 1)
        {
            for (int i = path.Count - 1; i >= 0; i--)
            {
                if (CanConnect(path[lastIndex], path[i]))
                {
                    newPath.Add(path[i]);
                    lastIndex = i;
                    break;

                }
            }
        }
        path = newPath;
    }
    bool CanConnect(Vector2Int start, Vector2Int end)
    {
        //判断两点是否可以连通
        int dx = Mathf.Abs(end.x - start.x);
        int dy = Mathf.Abs(end.y - start.y);
        if ((dx == 0 && dy == 1) || (dy == 0 && dx == 1))
        {
            return true;
        }
        return false;
    }
    public List<Vector2Int> GetNeighbors(Vector2Int point)
    {
        //优先检索右下
        List<Vector2Int> neighbors = new List<Vector2Int>();
        if (IsValidGrid(new Vector2Int(point.x + 1, point.y)))
        {
            //下
            neighbors.Add(new Vector2Int(point.x + 1, point.y));
        }
        if (IsValidGrid(new Vector2Int(point.x - 1, point.y)))
        {
            neighbors.Add(new Vector2Int(point.x - 1, point.y));
        }
        if (IsValidGrid(new Vector2Int(point.x, point.y + 1)))
        {
            //右
            neighbors.Add(new Vector2Int(point.x, point.y + 1));
        }
        if (IsValidGrid(new Vector2Int(point.x, point.y - 1)))
        {
            neighbors.Add(new Vector2Int(point.x, point.y - 1));
        }
        return neighbors;
    }
    public bool isGrid(Vector2Int point)
    {
        if (point.x >= 0 && point.x < row && point.y >= 0 && point.y < col)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    private bool IsValidGrid(Vector2Int point)
    {
        if (point.x >= 0 && point.x < row && point.y >= 0 && point.y < col)
        {
            if (data[point.x, point.y] != 0 && data[point.x, point.y] != 4)
                return true;
            else
                return false;
        }
        else
        {
            return false;
        }
    }
}
public class MapObject
{
    public GameObject[,] grounds;
    public MapObject(Map map)
    {
        grounds = new GameObject[map.row, map.col];
    }

}

public class GameStart : MonoBehaviour
{
    #region 变量声明
    enum role
    {
        Blank,
        Ground,
        Player,
        End,
        Broke,
        Ctrl
    }
    List<int> norGrounds = new List<int>() { 1, 2, 3, 5 };
    public int level;
    public int actTimesTop;
    int actTimes = 0;
    Transform Player;
    Transform End;
    Dictionary<Vector2Int, GameObject> ctrlkeys;
    public Transform TransitionCircle;
    GameObject key;
    public Text actNum;
    public GameObject dontPaste;
    public GameObject tuto;
    int tutoIndex = 0;

    TextAsset maptxt;
    Map map;
    MapObject mapObject;
    public Transform mapRoot;
    public Transform selectedGridRoot;
    public float interval;
    [Header("主角偏移位置")]
    public float offset;
    [Header("移动一格的时间")]
    public float duration;
    //bool playone;
    //已经被复制的格子的相对位置
    //List<Vector2Int> copySelectedGrids;
    List<Vector2Int> pasteSelectedGrids;
    List<GameObject> copyedGrounds;
    List<GameObject> coveredGrounds;
    List<Vector2Int> brokenPos;

    bool isGameEnd;
    bool isWin;
    bool justOne;
    public bool isDrag;
    bool haveRect;
    GameObject selectRectangle;
    //矩形初始大小
    Vector3 scale;
    public Rect selectRect;
    //拖动起始位置
    private Vector2 startPos;
    private Vector2 endPos;
    Vector2Int startGrid;
    //只有复制和粘贴两个阶段
    public bool isCopy;
    //拖动选完地块
    public bool selected;
    //是否处于自动寻路阶段
    public bool findPath;
    #endregion
    void Start()
    {
        TransitionCircle = FindObjectOfType<Transition>().transform;
        maptxt = Resources.Load<TextAsset>("Map/" + level.ToString());
        map = new Map(maptxt);
        mapObject = new MapObject(map);
        ctrlkeys = new Dictionary<Vector2Int, GameObject>();
        Generate(map);
        isCopy = true;
        //copySelectedGrids = new List<Vector2Int>();
        pasteSelectedGrids = new List<Vector2Int>();
        copyedGrounds = new List<GameObject>();
        coveredGrounds = new List<GameObject>();
        /*SelectedGrids = new List<Vector2Int>();*/
        brokenPos = map.GetBrokenPos();
        key = Resources.Load<GameObject>("Prefabs/key");
        key.GetComponent<ctrl>().SetNumOfCtrl(actTimesTop);
        key = Instantiate(key);
        actNum = GameObject.Find("ActNum").GetComponent<Text>();
        actNum.text = "剩余次数：" + (actTimesTop - actTimes).ToString();
        //引导
        tuto = dontPaste.transform.parent.GetChild(1).gameObject;
        GameObject levelText = dontPaste.transform.parent.GetChild(0).gameObject;
        levelText.GetComponent<Text>().text = "Level." + level.ToString();

        if (level == 0)
        {
            tuto.SetActive(true);
            tuto.GetComponent<Text>().text = "拖动选中所需地块，按Ctrl+C消耗次数完成复制";
        }
    }

    void Update()
    {
        if (level == 0 && tutoIndex == 3)
        {
            tutoIndex++;
            tuto.GetComponent<Text>().text = "次数消耗完后，猫猫会自己找小鱼干";
        }
        //重绘该场景
        if (isGameEnd && !justOne)
        {
            AudioManager.Instance.PlaySfx("lose");
            justOne = true;
            TransitionCircle.GetComponent<Transition>().GameOver(Player.position, false, level);
        }
        else if (isWin && !justOne)
        {
            justOne = true;
            var sequence = DOTween.Sequence();
            sequence.AppendCallback(() =>
            {
                Player.GetComponent<Animator>().SetTrigger("isWin");
                End.gameObject.SetActive(false);


            });
            //给序列增加延迟
            if (!isGameEnd)
                sequence.AppendInterval(1f);//播放动画需要
            sequence.OnComplete(() =>
            {
                TransitionCircle.GetComponent<Transition>().GameOver(Player.position, true, level);

            });

        }
        if (!isGameEnd && !isWin)
        {
            //if (isCopy)
            //{
            //复制-拖动选中阶段
            if (isDrag && haveRect)
            {
                isCopy = true;
                if (Input.GetMouseButtonUp(0))
                {
                    isDrag = false;
                    selected = true;
                }
                //绘制矩形
                Vector2 center = (startPos + endPos) / 2;
                selectRectangle.transform.position = center;
                selectRectangle.transform.localScale = new Vector3(scale.x * Mathf.Abs(startPos.x - endPos.x),
                    scale.y * Mathf.Abs(startPos.y - endPos.y), 1);
                selectRect = new Rect(center.x - Mathf.Abs(startPos.x - endPos.x) / 2, center.y - Mathf.Abs(startPos.y - endPos.y) / 2,
                    Mathf.Abs(startPos.x - endPos.x), Mathf.Abs(startPos.y - endPos.y));
                DislaySelected();
            }
            if (selected && isCopy)
            {
                //取消选中
                if (Input.GetMouseButtonDown(0))
                {
                    isCopy = false;
                    selected = false;
                    Recover();
                    //ClearCopySelected();
                    DestroyRect();
                    haveRect = false;

                }
            }
            if (Input.GetKey(KeyCode.C) && Input.GetKey(KeyCode.LeftControl) && isCopy && actTimes < actTimesTop && !findPath)
            {
                Debug.Log("复制");
                if (level == 0 && tutoIndex == 0)
                {
                    tutoIndex++;
                    tuto.GetComponent<Text>().text =
                        "点击某个位置，可预览在此处粘贴地块的情形";

                }
                AudioManager.Instance.PlaySfx("key");
                selected = false;
                GetSelectedGrids();
                Recover();
                isCopy = false;
                haveRect = false;
                DestroyRect();
                //消耗次数
                useActTimes();
            }
            //}
            //else
            //{
            //粘贴-选中阶段
            if (Input.GetKey(KeyCode.V) && Input.GetKey(KeyCode.LeftControl) && selected && !isCopy && actTimes < actTimesTop)
            {
                if (level == 0 && tutoIndex == 2)
                {
                    tutoIndex++;
                    GameObject.Find("TutoUI").SetActive(false);

                }
                AudioManager.Instance.PlaySfx("key");
                Debug.Log("粘贴");
                selected = false;
                Paste();

                //消耗次数
                useActTimes();
            }
        }
    }
    void GameOver()
    {
        if (Player != null && !isGameEnd && !isWin)
        {
            Vector2Int playerPos = new Vector2Int(Player.GetComponent<Player>().row, Player.GetComponent<Player>().col);
            if (map.data[playerPos.x, playerPos.y] == 4)
            {
                Debug.Log("Game Over");
                Player.gameObject.SetActive(false);
                isGameEnd = true;

            }
            else if (map.data[playerPos.x, playerPos.y] == 3)
            {
                Debug.Log("Win");
                isWin = true;
            }
            else if (map.data[playerPos.x, playerPos.y] == 5)
            {
                Player.GetComponent<Animator>().SetTrigger("reset");
                map.UpdateStartPos(new Vector2Int(playerPos.x, playerPos.y));
                Destroy(ctrlkeys[new Vector2Int(playerPos.x, playerPos.y)]);
                //增加行动次数
                actTimesTop++;
                actNum.text = "剩余次数：" + (actTimesTop - actTimes).ToString();
                key.GetComponent<ctrl>().AddCtrl();

            }
        }

    }
    void DestroyRect()
    {
        var rec = selectRectangle;
        selectRectangle = null;
        if (rec != null)
            Destroy(rec);
    }
    //生成地图实例
    public void Generate(Map map)
    {
        for (int i = 0; i < map.data.GetLength(0); i++)
        {
            for (int j = 0; j < map.data.GetLength(1); j++)
            {
                if (norGrounds.Contains(map.data[i, j]))
                {
                    //初始化地块
                    GameObject obj;
                    int type = UnityEngine.Random.Range(1, 5);
                    //int type = 4;
                    obj = Resources.Load<GameObject>("Prefabs/ground");
                    obj.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Arts/Ground/" + type.ToString());
                    obj.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Arts/Ground/" + type.ToString() + "选");
                    obj = Instantiate(obj, mapRoot);
                    //obj.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite= Resources.Load<Sprite>("Arts/"+type.ToString());
                    obj.transform.localPosition = new Vector3(j * interval, -i * interval, 0);
                    for (int i2 = 0; i2 < obj.transform.childCount; i2++)
                    {
                        useInvoke(obj.transform.GetChild(i2).gameObject, "Init", new object[] { i, j, this });
                    }

                    mapObject.grounds[i, j] = obj;
                }
                else if (map.data[i, j] == 0)
                {
                    //初始化空白地块
                    GameObject obj = Resources.Load<GameObject>("Prefabs/blank");
                    obj = Instantiate(obj, mapRoot);
                    obj.transform.localPosition = new Vector3(j * interval, -i * interval, 0);
                    for (int i2 = 0; i2 < obj.transform.childCount; i2++)
                    {
                        useInvoke(obj.transform.GetChild(i2).gameObject, "Init", new object[] { i, j, this });
                    }
                    mapObject.grounds[i, j] = obj;
                }
                else if (map.data[i, j] == 4)
                {
                    GameObject obj;
                    int type = UnityEngine.Random.Range(1, 5);
                    //int type = 4;
                    obj = Resources.Load<GameObject>("Prefabs/broke");
                    obj.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Arts/Ground/" + type.ToString() + "坏");
                    obj = Instantiate(obj, mapRoot);
                    //obj.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite= Resources.Load<Sprite>("Arts/"+type.ToString());
                    obj.transform.localPosition = new Vector3(j * interval, -i * interval, 0);
                    for (int i2 = 0; i2 < obj.transform.childCount; i2++)
                    {
                        useInvoke(obj.transform.GetChild(i2).gameObject, "Init", new object[] { i, j, this });
                    }

                    mapObject.grounds[i, j] = obj;
                }
                if (map.data[i, j] == 2)
                {
                    //玩家
                    GameObject obj = Resources.Load<GameObject>("Prefabs/Player");
                    obj = Instantiate(obj, mapRoot);
                    obj.transform.localPosition = new Vector3(j * interval, offset - i * interval, 0);
                    obj.GetComponent<Player>().Init(i, j, this);
                    Player = obj.transform;
                }
                else if (map.data[i, j] == 3)
                {
                    //终点
                    GameObject obj = Resources.Load<GameObject>("Prefabs/End");
                    obj = Instantiate(obj, mapRoot);
                    obj.transform.localPosition = new Vector3(j * interval, -i * interval, 0);
                    End = obj.transform;
                }
                else if (map.data[i, j] == 5)
                {
                    //终点
                    GameObject obj = Resources.Load<GameObject>("Prefabs/Ctrl");
                    obj = Instantiate(obj, mapRoot);
                    obj.transform.localPosition = new Vector3(j * interval, -i * interval, 0);
                    ctrlkeys.Add(new Vector2Int(i, j), obj);
                }
            }

        }
        TransitionCircle.GetComponent<Transition>().GameStart(Player.position);
    }

    public void UpdateDragPos(bool isStart, Vector2 pos, Vector2Int gridPos)
    {
        if (isStart)
        {
            Recover();
            //ClearCopySelected();
            DestroyRect();

            startPos = pos;
            selectRectangle = Resources.Load<GameObject>("Prefabs/Rectangle");
            Vector3 point = new Vector3(gridPos.y * interval, -gridPos.x * interval, 0) + mapRoot.position;
            //顶点左上角
            startPos = point + new Vector3(-interval / 2, interval / 2, 0);
            selectRectangle = Instantiate(selectRectangle, point, Quaternion.identity);
            scale = selectRectangle.transform.localScale;
            selectRect = new Rect(point.x - interval / 2, point.y - interval / 2, interval, interval);
            haveRect = true;
        }
        else
        {
            //顶点右下角
            Vector3 point = new Vector3(interval / 2, -interval / 2, 0) + new Vector3(gridPos.y * interval, -gridPos.x * interval, 0)
                + mapRoot.position;
            endPos = point;
        }
    }
    private void DislaySelected()
    {
        //pasteSelectedGrids.Clear();
        for (int i = 0; i < map.row; i++)
        {
            for (int j = 0; j < map.col; j++)
            {
                var CurrentGrid = mapObject.grounds[i, j];
                if (CurrentGrid != null)
                {
                    Vector2 screenPos = CurrentGrid.transform.position;
                    if (selectRect.Contains(screenPos))
                    {
                        if (map.data[i, j] == 0)
                            CurrentGrid.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 1);
                        else if (norGrounds.Contains(map.data[i, j]))
                        {
                            CurrentGrid.transform.GetChild(0).gameObject.SetActive(false);
                            CurrentGrid.transform.GetChild(1).gameObject.SetActive(true);
                        }
                    }
                    else
                    {
                        if (map.data[i, j] == 0)
                            CurrentGrid.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
                        else if (norGrounds.Contains(map.data[i, j]))
                        {
                            CurrentGrid.transform.GetChild(1).gameObject.SetActive(false);
                            CurrentGrid.transform.GetChild(0).gameObject.SetActive(true);
                        }
                    }
                }

            }
        }
    }
    //确认复制时保存选中的格子
    void GetSelectedGrids()
    {
        foreach (var ground in copyedGrounds)
        {
            Destroy(ground);
        }
        copyedGrounds.Clear();
        pasteSelectedGrids.Clear();
        for (int i = 0; i < map.row; i++)
        {
            for (int j = 0; j < map.col; j++)
            {
                var CurrentGrid = mapObject.grounds[i, j];
                if (CurrentGrid != null)
                {
                    Vector2 screenPos = CurrentGrid.transform.position;
                    if (selectRect.Contains(screenPos))
                    {
                        //默认为虚影状态
                        GameObject copyedObj;
                        if (map.data[i, j] != 4)
                        {
                            copyedObj = Instantiate(CurrentGrid, selectedGridRoot);
                            if (copyedObj.transform.tag == "Ground")
                            {
                                Transform copyedTransform = copyedObj.transform.GetChild(1);
                                var color = copyedTransform.GetComponent<SpriteRenderer>().color;
                                color.a = 0.5f;
                                copyedTransform.GetComponent<SpriteRenderer>().color = color;
                            }
                            else
                            {
                                Transform copyedTransform = copyedObj.transform.GetChild(0);
                                var color = copyedTransform.GetComponent<SpriteRenderer>().color;
                                color.a = 0.5f;
                                copyedTransform.GetComponent<SpriteRenderer>().color = color;
                            }
                        }
                        else
                        {
                            string content = "复制的碎裂地块会变成空白地块";
                            DisplayTuto(content);
                            CurrentGrid = Resources.Load<GameObject>("Prefabs/blank");
                            copyedObj = Instantiate(CurrentGrid, selectedGridRoot);

                            Transform copyedTransform = copyedObj.transform.GetChild(0);
                            var color = copyedTransform.GetComponent<SpriteRenderer>().color;
                            color.a = 0.5f;
                            copyedTransform.GetComponent<SpriteRenderer>().color = color;

                            for (int i2 = 0; i2 < copyedObj.transform.childCount; i2++)
                            {
                                useInvoke(copyedObj.transform.GetChild(i2).gameObject, "Init", new object[] { i, j, this });
                            }
                        }

                        //以左上角格子为原点，计算相对位置
                        if (pasteSelectedGrids.Count == 0)
                        {
                            copyedObj.transform.localPosition = Vector3.zero;
                            pasteSelectedGrids.Add(new Vector2Int(0, 0));
                            startGrid = new Vector2Int(i, j);
                        }
                        else
                        {
                            copyedObj.transform.localPosition = new Vector3((j - startGrid.y) * interval, -(i - startGrid.x) * interval, 0);
                            pasteSelectedGrids.Add(new Vector2Int(i - startGrid.x, j - startGrid.y));

                        }
                        copyedObj.SetActive(false);
                        copyedGrounds.Add(copyedObj);
                    }
                }

            }
        }

    }
    //获取粘贴位置
    public void GetPasteGrid(Vector2Int pos)
    {
        if (level == 0 && tutoIndex == 1)
        {
            tutoIndex++;
            tuto.GetComponent<Text>().text =
                "确认后按Ctrl+V，消耗次数完成粘贴";

        }
        startGrid = pos;
        //恢复上次被覆盖的格子
        foreach (var grid in coveredGrounds)
        {
            grid.SetActive(true);
        }
        coveredGrounds.Clear();
        selectedGridRoot.gameObject.SetActive(false);
        //让被覆盖的格子失活并存起来
        for (int i = 0; i < pasteSelectedGrids.Count; i++)
        {
            Vector2Int point = new Vector2Int(startGrid.x + pasteSelectedGrids[i].x, startGrid.y + pasteSelectedGrids[i].y);
            if (map.isGrid(point))
            {
                var currentGrid = mapObject.grounds[point.x, point.y];
                if (currentGrid != null)
                {
                    coveredGrounds.Add(currentGrid);
                    currentGrid.SetActive(false);
                }
            }
            else
            {
                //超出范围
                foreach (var grid in coveredGrounds)
                {
                    grid.SetActive(true);
                }
                dontPaste.SetActive(true);
                var sequence = DOTween.Sequence();
                sequence.AppendInterval(1f);
                sequence.AppendCallback(() =>
                {
                    dontPaste.SetActive(false);
                });
                coveredGrounds.Clear();
                return;
            }

        }
        selectedGridRoot.gameObject.SetActive(true);
        //设置选中格子的位置为基准
        selectedGridRoot.position = mapRoot.position + new Vector3(pos.y * interval, -pos.x * interval, 0);
        //出现虚影
        for (int i = 0; i < copyedGrounds.Count; i++)
        {
            //var currentGrid = copyedGrounds[i].transform;
            //if (currentGrid.tag == "Ground")
            //{
            //    var color = currentGrid.GetChild(1).GetComponent<SpriteRenderer>().color;
            //    color.a = 0.5f;
            //    currentGrid.GetChild(1).GetComponent<SpriteRenderer>().color = color;
            //}
            //else if (currentGrid.tag == "Broke" || currentGrid.tag == "Blank")
            //{
            //    var color = currentGrid.GetChild(0).GetComponent<SpriteRenderer>().color;
            //    color.a = 0.5f;
            //    currentGrid.GetChild(0).GetComponent<SpriteRenderer>().color = color;
            //}
            copyedGrounds[i].SetActive(true);
            //更新格子位置
            for (int i2 = 0; i2 < copyedGrounds[i].transform.childCount; i2++)
            {
                useInvoke(copyedGrounds[i].transform.GetChild(i2).gameObject, "UpdatePos", new object[]
                { pos.x + pasteSelectedGrids[i].x, pos.y + pasteSelectedGrids[i].y });
            }
        }
    }
    //粘贴
    void Paste()
    {
        //销毁被覆盖的格子
        foreach (var grid in coveredGrounds)
        {
            Destroy(grid);

        }
        coveredGrounds.Clear();
        //将虚影实化归到地图根节点下，并更新地图数据
        for (int i = 0; i < copyedGrounds.Count; i++)
        {
            var currentGrid = Instantiate(copyedGrounds[i]).transform;
            currentGrid.position = copyedGrounds[i].transform.position;
            //从虚影回归正常状态
            if (currentGrid.tag == "Ground")
            {
                var color = currentGrid.GetChild(1).GetComponent<SpriteRenderer>().color;
                color.a = 1f;
                currentGrid.GetChild(1).GetComponent<SpriteRenderer>().color = color;
                currentGrid.GetChild(0).gameObject.SetActive(true);
                currentGrid.GetChild(1).gameObject.SetActive(false);

            }
            else if (currentGrid.tag == "Broke")
            {
                var color = currentGrid.GetChild(0).GetComponent<SpriteRenderer>().color;
                color.a = 1f;
                currentGrid.GetChild(0).GetComponent<SpriteRenderer>().color = color;
            }
            else if (currentGrid.tag == "Blank")
            {
                var color = currentGrid.GetChild(0).GetComponent<SpriteRenderer>().color;
                color.a = 0f;
                currentGrid.GetChild(0).GetComponent<SpriteRenderer>().color = color;
            }
            currentGrid.parent = mapRoot;
            mapObject.grounds[startGrid.x + pasteSelectedGrids[i].x, startGrid.y + pasteSelectedGrids[i].y] = currentGrid.gameObject;
            if (currentGrid.tag == "Ground")
                map.data[startGrid.x + pasteSelectedGrids[i].x, startGrid.y + pasteSelectedGrids[i].y] = 1;
            else if (currentGrid.tag == "Broke")
                map.data[startGrid.x + pasteSelectedGrids[i].x, startGrid.y + pasteSelectedGrids[i].y] = 4;
            else if (currentGrid.tag == "Blank")
                map.data[startGrid.x + pasteSelectedGrids[i].x, startGrid.y + pasteSelectedGrids[i].y] = 0;

        }
        //copyedGrounds.Clear();
        selectedGridRoot.gameObject.SetActive(false);
        //重设起始点和终点的位置
        RevertGround(true, map.SetStartPos());
        RevertGround(true, map.SetEndPos());
        //重设ctrl键地块位置
        foreach (var pos in map.SetCtrlPos())
        {
            RevertGround(true, pos, false, true);
        }
        //重设碎裂地块
        map.SetBrokenPos(brokenPos);
        foreach (var pos in brokenPos)
        {
            RevertGround(false, pos);
        }

        //AutoGetEnd();
        //切换到复制阶段
        //isCopy = true;
    }
    //消耗次数
    void useActTimes()
    {
        actTimes++;
        key.GetComponent<ctrl>().DeleteCtrl();
        actNum.text = "剩余次数：" + (actTimesTop - actTimes).ToString();
        if (actTimes == actTimesTop)
        {
            AutoGetEnd();
        }
    }
    void AutoGetEnd()
    {
        if (map.IsConnected())
        {
            findPath = true;
            map.SimplifyPath();

            var sequence = DOTween.Sequence();
            var scale = Player.localScale;
            //Vector3[] path = new Vector3[map.path.Count];
            //for (int i = 0; i < map.path.Count; i++)
            //{
            //    path[i] = mapRoot.position + new Vector3(map.path[i].y * interval, offset - map.path[i].x * interval, 0);
            //}
            //sequence.Append(Player.DOPath(path, duration*(map.path.Count-1), PathType.CatmullRom)).SetEase(Ease.OutQuad);
            for (int i = 1; i < map.path.Count; i++)
            {
                var pos = map.path[i];
                //bool first = true;
                Vector3 targetPos = mapRoot.position + new Vector3(map.path[i].y * interval, offset - map.path[i].x * interval, 0);
                //先调整方向
                sequence.AppendCallback(() =>
                {
                    if (!isGameEnd)
                    {
                        if (Player.position.x > targetPos.x)
                        {
                            //向左
                            Player.GetComponent<Animator>().SetTrigger("isLeft");
                        }
                        else if (Player.position.x < targetPos.x)
                        {
                            Player.GetComponent<Animator>().SetTrigger("isRight");
                        }
                        if (Player.position.y < targetPos.y)
                        {
                            Player.GetComponent<Animator>().SetTrigger("isUp");
                        }
                        else if (Player.position.y > targetPos.y)
                        {
                            Player.GetComponent<Animator>().SetTrigger("isDown");
                        }
                    }
                });
                //再移动
                //sequence.Append(Player.DOMove(targetPos, duration)).SetEase(Ease.OutQuad);
                sequence.Append(Player.DOMove(targetPos, duration)).Join(Player.DOScale(scale * 1.1f, 0.1f)).SetEase(Ease.OutQuad);
                //sequence.Append(Player.DOScale(scale * 1.2f, 0.1f)).SetEase(Ease.OutQuad);
                sequence.Append(Player.DOScale(scale, 0.1f)).SetEase(Ease.OutQuad);
                sequence.AppendCallback(() =>
                {
                    Player.GetComponent<Player>().UpdatePos(pos.x, pos.y);
                    if (!isGameEnd && !isWin)
                    {
                        //地块塌陷
                        List<Vector2Int> brokes = map.GetBrokenPos();
                        foreach (var pos in brokes)
                        {
                            List<Vector2Int> neighbors = map.GetNeighbors(pos);
                            map.SetBrokenPos(neighbors);
                        }
                        brokes = map.GetBrokenPos();
                        foreach (var pos in brokes)
                        {
                            RevertGround(false, pos, true);
                        }
                    }
                    //游戏结束判定
                    GameOver();
                });
            }
            sequence.OnComplete(() =>
            {
                findPath = false;
            });
            #region 旧版切换场景
            //sequence.AppendCallback(() =>
            //    {
            //        if (!isGameEnd)
            //        {
            //            Player.GetComponent<Animator>().SetTrigger("isWin");
            //            End.gameObject.SetActive(false);
            //        }

            //    });
            ////给序列增加延迟
            ////if (!isGameEnd)
            ////    sequence.AppendInterval(0.7f);//播放动画需要
            //sequence.OnComplete(() =>
            //{
            //    if (!isGameEnd)
            //    {
            //        Debug.Log("切换场景");
            //        TransitionCircle.GetComponent<Transition>().GameOver(Player.position, true, level);
            //    }
            //});
            #endregion
        }
        else
        {
            isGameEnd = true;
        }
    }
    //清空待复制的物体
    //void ClearCopySelected()
    //{
    //    copySelectedGrids.Clear();
    //    //for (int i = 0; i < copyedGroundsTemp.Count; i++)
    //    //{
    //    //    Destroy(copyedGroundsTemp[i]);
    //    //}
    //    //copyedGroundsTemp.Clear();
    //}
    //隐藏虚影，恢复被覆盖的原地块
    public void HideShadow()
    {
        foreach (var grid in copyedGrounds)
        {
            grid.SetActive(false);
        }

        foreach (var ground in coveredGrounds)
        {
            ground.SetActive(true);
        }
        coveredGrounds.Clear();
    }

    //恢复地图
    public void Recover()
    {

        for (int i = 0; i < map.row; i++)
            for (int j = 0; j < map.col; j++)
            {
                if (map.data[i, j] == 0)
                {
                    //todo:待删
                    if (mapObject.grounds[i, j] != null)
                        mapObject.grounds[i, j].transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
                    else
                        Debug.Log(i + " " + j);
                }
                else if (norGrounds.Contains(map.data[i, j]))
                {
                    mapObject.grounds[i, j].transform.GetChild(1).gameObject.SetActive(false);
                    mapObject.grounds[i, j].transform.GetChild(0).gameObject.SetActive(true);
                }
                else if (map.data[i, j] == 4)
                {
                    mapObject.grounds[i, j].transform.GetChild(0).gameObject.SetActive(true);
                }
            }

    }
    //恢复某些硬钉子地块（无法被粘贴改变的地块）
    //isNormal:是否是起点和终点地块，false表示是坏地块
    void RevertGround(bool isNormal, Vector2Int pos, bool isSetBroken = false, bool isCtrl = false)
    {
        var tempObj = mapObject.grounds[pos.x, pos.y];
        int groundIndex = tempObj.transform.GetChild(0).GetComponent<Ground>().index;

        if ((isNormal && groundIndex != 1) || (!isNormal && groundIndex != 4))
        {
            //初始化地块
            GameObject obj;
            int type = UnityEngine.Random.Range(1, 5);
            if (isNormal)
            {
                string content;
                if (!isCtrl)
                {
                    content = "起点和终点地块不能被空白地块覆盖哦";
                }
                else
                {
                    content = "Ctrl键地块不能被空白地块覆盖哦";
                }
                DisplayTuto(content);
                obj = Resources.Load<GameObject>("Prefabs/ground");
                obj.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Arts/Ground/" + type.ToString());
                obj.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Arts/Ground/" + type.ToString() + "选");
            }
            else
            {
                if (!isSetBroken)
                {
                    string content = "碎裂地块无法被其他地块覆盖哦";
                    DisplayTuto(content);
                }

                obj = Resources.Load<GameObject>("Prefabs/broke");
                obj.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Arts/Ground/" + type.ToString() + "坏");
            }
            obj = Instantiate(obj, mapRoot);
            //obj.transform.GetChild(1).GetComponent<SpriteRenderer>().sprite= Resources.Load<Sprite>("Arts/"+type.ToString());
            obj.transform.localPosition = new Vector3(pos.y * interval, -pos.x * interval, 0);
            for (int i2 = 0; i2 < obj.transform.childCount; i2++)
            {
                useInvoke(obj.transform.GetChild(i2).gameObject, "Init", new object[] { pos.x, pos.y, this });
            }

            mapObject.grounds[pos.x, pos.y] = obj;
            if (tempObj != null)
            {
                Destroy(tempObj);
            }
        }
    }
    //使用反射调用方法
    public void useInvoke(GameObject obj, string funcName, object[] paras)
    {
        //获取所有自定义脚本
        var scripts = obj.GetComponents<MonoBehaviour>();
        foreach (var script in scripts)
        {
            //获取脚本类型
            var scriptType = script.GetType();
            //获取对应方法
            var method = scriptType.GetMethod(funcName);
            if (method != null)
            {
                //使用反射调用方法
                method.Invoke(script, paras);
            }
        }
    }
    void outToText()
    {
        string str = "";
        for (int i = 0; i < map.data.GetLength(0); i++)
        {
            for (int j = 0; j < map.data.GetLength(1); j++)
            {
                str += map.data[i, j].ToString();
            }
            str += "\n";
        }
        Debug.Log(str);
    }
    void DisplayTuto(string content)
    {
        tuto.SetActive(true);
        tuto.GetComponent<Text>().text = content;
        var seq = DOTween.Sequence();
        seq.AppendInterval(3f);
        seq.AppendCallback(() =>
        {
            tuto.SetActive(false);
        });
    }
    //public void RePlay()
    //{
    //    TransitionCircle.GetComponent<Transition>().GameOver(Player.position, false, level);
    //}
}