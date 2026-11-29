using UnityEngine;

public sealed class Horror2DPreviewDanger : MonoBehaviour
{
    private static readonly int Danger = Animator.StringToHash("Danger");
    public Animator[] Actors;
    private int appliedDanger = -1;

    private void Update()
    {
        float progress = Mathf.Repeat(Time.timeSinceLevelLoad, 8f);
        int value = progress >= 2f && progress < 6.5f ? 100 : 0;
        if (value == appliedDanger)
            return;

        foreach (Animator actor in Actors)
            actor.SetInteger(Danger, value);
        appliedDanger = value;
    }
}
