using UnityEngine;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.BK._00_Script;

public class SpeakerDevice : MonoBehaviour, IDeviceSwitch
{
    [Header("Speaker")]
    [SerializeField] private AudioSource audioSource;

    [Header("Power")]
    [SerializeField] private ElectricalManager electricalManager;
    [SerializeField] private int eleAmount = 10;

    [Header("Monster")]
    [SerializeField] private MonsterMove monsterMove;

    public bool IsOn { get; private set; }

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false; 
            audioSource.Stop();
        }

        IsOn = false;
    }

    public void SetOn(bool isOn)
    {
        if (isOn)
        {
            if (IsOn || audioSource == null || electricalManager == null)
                return;

            if (electricalManager.CurrentEt < eleAmount)
                return;

            electricalManager.UseElectrical(eleAmount);

            IsOn = true;
            audioSource.Play();
            MoveMonsterToCurrentCamera();
        }
        else
        {
            TurnOff();
        }
    }

    private void MoveMonsterToCurrentCamera() //AI 사용
    {
        if (monsterMove == null)
            return;

        Camera currentCamera = Camera.main;

        if (currentCamera != null)
        {
            Vector3 targetPosition = currentCamera.transform.position;
            targetPosition.z = monsterMove.transform.position.z;

            monsterMove.MonstersMove(targetPosition);
        }
    }

    private void TurnOff()
    {
        IsOn = false;

        if (audioSource != null)
            audioSource.Stop();
    }
}