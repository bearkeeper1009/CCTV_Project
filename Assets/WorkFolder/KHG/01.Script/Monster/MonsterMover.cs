using System.Collections;
using UnityEngine;

public class KHG_MonsterMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private SpeakerDevice speakerDevice;

    private Coroutine moveCoroutine;

    public void MoveToCurrentCameraIfSpeakerOn()
    {
        if (speakerDevice == null || !speakerDevice.IsOn)
            return;

        Camera currentCamera = Camera.main;
        if (currentCamera == null)
            return;

        Vector3 targetPosition = currentCamera.transform.position;
        targetPosition.z = transform.position.z;

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(MoveRoutine(targetPosition));
    }

    private IEnumerator MoveRoutine(Vector3 targetPosition)
    {
        while (Vector3.Distance(transform.position, targetPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;
        moveCoroutine = null;
    }
}