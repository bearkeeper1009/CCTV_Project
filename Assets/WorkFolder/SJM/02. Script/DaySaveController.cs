using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


[Serializable]
public class DayCheckpoint
{
    public int day;
    public int targetQuota;
    public int[] monsterIds;
    public int activeMonsterCount;
    public bool pendingDayVideo;
}


public class DaySaveController : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private TextMeshProUGUI continueButtonLabel;
    
    
    private const string CheckpointKey = "Saved_DayCheckpoint_v1";
    private const string OldDayKey = "Saved_CurrentDay";
    private const string OldHasSaveKey = "Saved_HasData";


    private void Awake()
    {
        if (continueButton == null)
            return;

        var checkpoint = LoadCheckPoint();
        bool hasCheckpoint = checkpoint != null;
        continueButton.interactable = hasCheckpoint;

        if (continueButtonLabel == null)
            return;

        continueButtonLabel.text = hasCheckpoint ? $"{checkpoint.day}일차 이어하기" : "이어하기";

        if (!hasCheckpoint)
            continueButtonLabel.alpha *= 0.45f;
    }


    public static void SaveCheckPoint(DayCheckpoint checkpoint)
    {
        PlayerPrefs.SetString(CheckpointKey, JsonUtility.ToJson(checkpoint));
        PlayerPrefs.Save();
    }

    public static DayCheckpoint LoadCheckPoint()
    {
        if (PlayerPrefs.HasKey(CheckpointKey))
        {
            var checkPoint = JsonUtility.FromJson<DayCheckpoint>(
                PlayerPrefs.GetString(CheckpointKey));

            if (checkPoint != null && checkPoint.day >= 1 && checkPoint.day <= 5)
                return checkPoint;
        }

        if (PlayerPrefs.GetInt(OldHasSaveKey, 0) == 1)
        {
            return new DayCheckpoint
            {
                day = Mathf.Clamp(PlayerPrefs.GetInt(OldDayKey, 1), 1, 5)
            };
        }

        return null;
    }

    public void OnClickNewGame()
    {
        PlayerPrefs.DeleteKey(CheckpointKey);
        PlayerPrefs.DeleteKey(OldDayKey);
        PlayerPrefs.DeleteKey(OldHasSaveKey);
        PlayerPrefs.Save();

        SceneManager.LoadScene("PJHScene");
    }

    public void OnClickContinue()
    {
        SceneManager.LoadScene("PJHScene");
    }
    
    

}
