using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingSetting : MonoBehaviour
{
    public GameObject[] movingBlocks; // 4 blocks
    public Vector3[] cornerPositions; // stop positions
    public float moveInterval = 3.0f; // move interval
    public float moveSpeed = 3.0f;    // move speed
    private float timer;
    private int currentRotationIndex = 0;
    private Vector3[] targetPositions; // target positions

    void Start()
    {
        // initialize stop positions
        cornerPositions = new Vector3[4];
        cornerPositions[0] = new Vector3(-23f, 0.5f, 23f); // top-left
        cornerPositions[1] = new Vector3(23f, 0.5f, 23f);  // top-right
        cornerPositions[2] = new Vector3(23f, 0.5f, -23f); // bottom-right
        cornerPositions[3] = new Vector3(-23f, 0.5f, -23f); // bottom-left

        // initialize target positions
        targetPositions = new Vector3[4];
        for (int i = 0; i < movingBlocks.Length; i++)
        {
            targetPositions[i] = movingBlocks[i].transform.position; // initialize to the current starting pos
        }
    }

    void Update()
    {
        // for each ele, move to its target pos
        for (int i = 0; i < movingBlocks.Length; i++)
        {
            movingBlocks[i].transform.position = Vector3.Lerp(movingBlocks[i].transform.position, targetPositions[i], moveSpeed * Time.deltaTime);
        }

        // update next target positions every `moveInterval` seconds
        timer += Time.deltaTime;
        if (timer >= moveInterval)
        {
            UpdateTargetPositions();
            timer = 0f; // reset timer
        }
    }

    // rolling to next target pos
    void UpdateTargetPositions()
    {
        for (int i = 0; i < movingBlocks.Length; i++)
        {
            int nextIndex = (i + currentRotationIndex) % 4;
            targetPositions[i] = cornerPositions[nextIndex];
        }

        // update rolling index
        currentRotationIndex = (currentRotationIndex + 1) % 4;
    }
}