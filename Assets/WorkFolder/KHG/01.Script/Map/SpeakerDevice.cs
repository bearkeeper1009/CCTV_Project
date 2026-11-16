using System.Collections;
using UnityEngine;
using WorkFolder.PJH._00.Scripts;
using WorkFolder.BK._00_Script;

public class SpeakerDevice : MonoBehaviour, IDeviceSwitch
{
    [Header("Speaker")]
    [SerializeField] private AudioSource audioSource;

    [Header("Power")]
    [SerializeField] private ElectricalManager electricalManager;
    [SerializeField] private int eleAmount = 1;
    [SerializeField] private float time = 2f;

    [Header("Monster")]
    [SerializeField] private MonsterMove monsterMove;

    public bool IsOn { get; private set; }

    private Coroutine SpeakCoroutine;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = true;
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

            if (electricalManager.CurrentEt <= 0)
                return;

            IsOn = true;
            audioSource.Play();
            MoveMonsterToCurrentCamera();
            SpeakCoroutine = StartCoroutine(useElectrical());
        }
        else
        {
            TurnOff();

            if (SpeakCoroutine != null)
            {
                StopCoroutine(SpeakCoroutine);
                SpeakCoroutine = null;
            }
        }
    }

    private void MoveMonsterToCurrentCamera()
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
    private IEnumerator useElectrical()
    {
        while (IsOn)
        {
            yield return new WaitForSeconds(time);

            if (!IsOn)
                yield break;

            electricalManager.UseElectrical(eleAmount);

            if (electricalManager.CurrentEt <= 0)
            {
                TurnOff();
                SpeakCoroutine = null;
                yield break;
            }
        }
    }
    private void TurnOff()
    {
        IsOn = false;

        if (audioSource != null)
            audioSource.Stop();
    }
}