using System.Collections;
using UnityEngine;

public class KHG_MonsterMover : MonoBehaviour
{
    public void MoveTo(Vector3 targetPosition)
    {
        targetPosition.z = transform.position.z;
        transform.position = targetPosition;
    }
}