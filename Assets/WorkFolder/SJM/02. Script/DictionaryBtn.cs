using System;
using UnityEngine;

public class DictionaryBtn : MonoBehaviour
{
    [SerializeField] private GameObject _dictionary;

    private void Awake()
    {
        _dictionary.SetActive(false);
    }

    public void  DictionaryOpen()
    {
      _dictionary.SetActive(true);
    }
    public void DictionaryClose()
    {
      _dictionary.SetActive(false);
    }
}
