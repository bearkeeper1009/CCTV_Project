using System;
using System.Collections;
using UnityEngine;

public class KHG_SettingUI : MonoBehaviour
{
    private float closeTime = 0.5f;
    private float openTime = 0.5f;
    [SerializeField] private GameObject Setting;

    private void Awake()
    {
        Setting.SetActive(false);
    }

    private void Open()
    {
        StartCoroutine(OpenDelay());
    }

    private IEnumerator OpenDelay()
    {
        yield return new WaitForSeconds(openTime);
        gameObject.SetActive(true);
    }
    
    /*private void Close()
    {
        StartCoroutine(CloseDelay());
    }

    private IEnumerator CloseDelay()
    {
        yield return new WaitForSeconds(closeTime);
        gameObject.SetActive(false);
    }*/
}
