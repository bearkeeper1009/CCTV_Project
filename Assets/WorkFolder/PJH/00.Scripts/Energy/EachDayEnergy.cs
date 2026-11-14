using System;
using UnityEngine;

public class EachDayEnergy : MonoBehaviour
{
    [SerializeField] private int[] dayMaxEnergy;
    public int ToDayEnergy { get; private set; }

    private void Start()
    {
        ToDayEnergy = dayMaxEnergy[0];
    }

    public void NextDay()
    {
        ToDayEnergy = dayMaxEnergy[TimeManager.CurrentDay - 1];
    }
}
