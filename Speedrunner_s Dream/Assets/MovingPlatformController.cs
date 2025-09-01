using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MovingPlatformController : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]
    List<Vector3> targetPositions = new List<Vector3>();
    [SerializeField] 
    float platSpeed = 1f;
    [SerializeField]
    bool hasPause;
    [SerializeField]
    float totalPauseTime = 0f;
    float pauseTime = 0f;
    void Start()
    {
        //foreach (Transform position in transform)
        //{
        //    targetPositions.Add(position.gameObject);
        //}
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        pauseTime -= Time.fixedDeltaTime;
        if (pauseTime <= 0)
        {
            transform.localPosition = Vector2.MoveTowards(transform.localPosition, targetPositions[0], Time.deltaTime * platSpeed);
        }
        if(transform.localPosition == targetPositions[0])
        {
            targetPositions.Add(targetPositions[0]);
            targetPositions.RemoveAt(0);
            if (hasPause)
            {
                pauseTime = totalPauseTime;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.transform.position.y > transform.position.y)
        {
            collision.transform.parent = transform;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        collision.transform.parent = null;
    }
}
