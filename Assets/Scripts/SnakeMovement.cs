using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SnakeMovement : MonoBehaviour
{
    public int initialSize = 3;
    public Transform segmentsPrefab;
    public float moveSpeed = 6f;
    private Vector2 direction = Vector2.right;
    private Vector2 lastPosition;
    private List<Transform> _segments = new List<Transform>();



    private bool isGameOver = false;

    // Start is called before the first frame update
    void Start()
    {
        ResetState();
        //Grow();

    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        // 监控性能
        if (Time.frameCount % 60 == 0) // 每60帧检查一次
        {
            Debug.Log($"当前帧率: {1f / Time.deltaTime:F1}");
        }

        HandleInput();
    }

    void FixedUpdate()
    {
/*        this.transform.position = new Vector3(
            Mathf.Round(this.transform.position.x) + moveSpeed*direction.x*Time.fixedDeltaTime,
            Mathf.Round(this.transform.position.y) + moveSpeed*direction.y*Time.fixedDeltaTime,
            0.0f
            ) ;*/


    }

    private void HandleInput()
    {
        if(Input.GetKeyDown(KeyCode.UpArrow)&& direction != Vector2.down){
            direction = Vector2.up;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) && direction != Vector2.up)
        {
            direction = Vector2.down;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) && direction != Vector2.left)
        {
            direction = Vector2.right;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) && direction != Vector2.right)
        {
            direction = Vector2.left;
        }
    }

    void Move()
    {
        if (isGameOver)
        {
            CancelInvoke(nameof(Move)); // 停止特定的Invoke调用
            return;
        }



        for (int i = _segments.Count - 1; i > 0; i--)
        {
            _segments[i].position = _segments[i - 1].position;
        }

        lastPosition = transform.position;
        Vector2 newPosition = (Vector2)transform.position + direction;
        transform.position = newPosition;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
        {
            isGameOver = true;
            Debug.Log("游戏结束，碰到了墙壁");
            ResetState();

        }else if (collision.CompareTag("Food"))
        {
            Debug.Log("蛇头位置：" + transform.position);
            Debug.Log("吃到食物");
            Destroy(collision.gameObject);
            FoodSpawer spawner = FindObjectOfType<FoodSpawer>();
            if(spawner != null)
            {
                spawner.SpawnFood();
            }

            Grow();
        }else if (collision.CompareTag("SnakeBody"))
        {
            isGameOver = true;
            Debug.Log("游戏结束，碰到了自己");
            ResetState();
        }
    }

    private void ResetState()
    {
        CancelInvoke(nameof(Move));
        direction = Vector2.right;
/*        _segments = new List<Transform>();
        _segments.Add(this.transform);*/

        for (int i = 1; i < _segments.Count; i++)
        {
            Destroy(_segments[i].gameObject);
        }

        _segments.Clear();
        _segments.Add(this.transform);

        for(int i= 1; i < this.initialSize; i++)
        {
            _segments.Add(Instantiate(this.segmentsPrefab));
        }

        this.transform.position = Vector3.zero;

        isGameOver = false;

        InvokeRepeating(nameof(Move), 0, 1f / moveSpeed);
    }

    private void Grow()
    {
        Transform segment = Instantiate(this.segmentsPrefab);
        // 如果当前只有蛇头，那么新段放在蛇头的后方（即蛇头移动的反方向）
        if (_segments.Count == 1)
        {
            segment.position = transform.position - new Vector3(direction.x, direction.y, 0);
        }
        else
        {
            segment.position = _segments[_segments.Count - 1].position;
        }
        Debug.Log("蛇身位置：" + segment.position);
        _segments.Add(segment);
    }
}
