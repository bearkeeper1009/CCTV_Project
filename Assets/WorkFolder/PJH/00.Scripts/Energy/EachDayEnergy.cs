using System;
using UnityEngine;
using WorkFolder.PJH._00.Scripts.Manager;

public class EachDayEnergy : MonoBehaviour
{
    [SerializeField] private int[] dayMaxEnergy;
    public int ToDayEnergy { get; private set; }

    private void Awake()
    {
        ToDayEnergy = dayMaxEnergy[0];
    }

    public void NextDay()
    {
        ToDayEnergy = dayMaxEnergy[TimeManager.CurrentDay - 1];
    }

    public void SetTargetQuota(int quota)
    {
        ToDayEnergy = quota;
    }
}
