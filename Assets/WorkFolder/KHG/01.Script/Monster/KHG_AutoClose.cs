using UnityEngine;

public class KHG_AutoClose : MonoBehaviour
{
    [SerializeField] private float closeDelay = 5f;

    private void Start()
    {
        Destroy(gameObject, closeDelay);
    }
}