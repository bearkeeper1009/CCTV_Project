using UnityEngine;
using WorkFolder.PJH._00.Scripts;

public class KHG_CameraSoundButton : MonoBehaviour
{
    [SerializeField] private MonoBehaviour electricalUserComponent;
    [SerializeField] private SoundManager soundManager;
    [SerializeField] private KHG_MonsterMover monsterMover;
    [SerializeField] private Transform[] cameraPositions;
    [SerializeField] private int currentCameraIndex;
    [SerializeField] private int powerCost = 10;

    private IUseElectrical electricalUser;

    private void Awake()
    {
        electricalUser = electricalUserComponent as IUseElectrical;

        if (electricalUser == null)
            Debug.LogError("연결한 컴포넌트가 IUseElectrical을 구현해야 합니다.", this);
    }

    public void PlaySoundAndMoveMonster()
    {
        if (electricalUser == null || soundManager == null || monsterMover == null)
            return;

        if (cameraPositions == null || cameraPositions.Length == 0 || currentCameraIndex < 0 || currentCameraIndex >= cameraPositions.Length)
            
        {
            Debug.LogWarning("카메라 위치와 현재 인덱스를 확인하세요.", this);
            return;
        }

        electricalUser.UseElectrical(powerCost);
        soundManager.PlayButtonSound();
        monsterMover.MoveTo(cameraPositions[currentCameraIndex].position);
    }

    public void SetCurrentCameraIndex(int index)
    {
        if (cameraPositions == null || cameraPositions.Length == 0)
            return;

        currentCameraIndex = Mathf.Clamp(index, 0, cameraPositions.Length - 1);
    }
}