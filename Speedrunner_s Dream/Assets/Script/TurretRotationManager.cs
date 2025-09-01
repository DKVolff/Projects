using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretRotationManager : MonoBehaviour
{

    public GameObject targetObject;

    [SerializeField]
    float speed = 1f;
    [SerializeField]
    bool isFixedAngle;
    [SerializeField]
    float angle;
    [SerializeField]
    float detectionRange = 8;

    bool playerFound;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        foreach (var collider in Physics2D.OverlapCircleAll(transform.position, detectionRange))
        {
            if (collider.tag == "Player")
            {
                targetObject = collider.gameObject;
                break;
            }
            else
            {
                targetObject = null;
            }
        }
        if (!isFixedAngle)
        {



            if (targetObject != null)
            {
                Vector2 direction = (targetObject.transform.position - transform.position);
                float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                transform.rotation = Quaternion.Slerp(transform.rotation, new Quaternion(rotation.x, rotation.y, -rotation.z, rotation.w), 1);
            }
        }

    }
}
