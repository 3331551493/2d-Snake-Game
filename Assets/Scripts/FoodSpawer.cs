using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class FoodSpawer : MonoBehaviour
{
    public GameObject foodPrefab;
    public Vector2 gridSize = new Vector2(32, 22);

    // Start is called before the first frame update
    void Start()
    {
        SpawnFood();
    }

    public void SpawnFood()
    {
        int x = Mathf.RoundToInt(Random.Range(-gridSize.x / 2, gridSize.x / 2));
        int y = Mathf.RoundToInt(Random.Range(-gridSize.y / 2, gridSize.y / 2));
        Vector2 spawnPosition = new Vector2(x, y);

        //生成食物
        Instantiate(foodPrefab, spawnPosition, Quaternion.identity);

        Debug.Log("食物生成位置：" + spawnPosition);
    }


}
