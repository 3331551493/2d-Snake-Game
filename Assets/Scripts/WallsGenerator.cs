using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallsGenerator : MonoBehaviour
{
    [Header("墙壁设置")]
    public GameObject wallSegmentPrefab; // 墙壁段预制体
    public float gameAreaWidth = 20f;
    public float gameAreaHeight = 20f;
    public float wallThickness = 0.2f;

    void Start()
    {
        CreateWallsWithPrefab();
    }

    void CreateWallsWithPrefab()
    {
        if (wallSegmentPrefab == null)
        {
            Debug.LogError("请分配墙壁段预制体！");
            return;
        }

        // 计算墙壁位置和尺寸
        float halfWidth = gameAreaWidth / 2;
        float halfHeight = gameAreaHeight / 2;

        // 创建上下墙壁
        for (float x = -halfWidth; x <= halfWidth; x += 1f)
        {
            CreateWallSegment(new Vector2(x, halfHeight), new Vector2(1f, wallThickness)); // 上墙
            CreateWallSegment(new Vector2(x, -halfHeight), new Vector2(1f, wallThickness)); // 下墙
        }

        // 创建左右墙壁（避免角落重复）
        for (float y = -halfHeight + 1f; y < halfHeight; y += 1f)
        {
            CreateWallSegment(new Vector2(halfWidth, y), new Vector2(wallThickness, 1f)); // 右墙
            CreateWallSegment(new Vector2(-halfWidth, y), new Vector2(wallThickness, 1f)); // 左墙
        }
    }

    void CreateWallSegment(Vector2 position, Vector2 size)
    {
        GameObject wall = Instantiate(wallSegmentPrefab, position, Quaternion.identity);
        wall.transform.SetParent(transform);
        wall.tag = "Wall";
        wall.name = "WallSegment";

        // 调整碰撞器大小
        BoxCollider2D collider = wall.GetComponent<BoxCollider2D>();
        if (collider != null)
        {
            collider.size = size;
        }

        // 调整精灵大小
        SpriteRenderer renderer = wall.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            wall.transform.localScale = size;
        }
    }
}
