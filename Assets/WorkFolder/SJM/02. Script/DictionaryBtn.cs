using System;
using UnityEngine;
using UnityEngine.Serialization;

public class DictionaryBtn : MonoBehaviour
{
    [SerializeField] private GameObject _dictionary001;
  
    private void Awake()
    {
        _dictionary001.SetActive(false);
    
    }

    public void  DictionaryOpen_001()
    {
      _dictionary001.SetActive(true);
      
     
    }
    
    
    public void DictionaryClose_001()
    {
      _dictionary001.SetActive(false);
    }
   
}
