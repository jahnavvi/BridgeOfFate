using UnityEngine;
using DG.Tweening;

public class RoamingMover : MonoBehaviour
{
    [Header("Target to Move")]
    public Transform targetObject;

    [Header("Roaming Settings")]
    public Vector3 offset = new Vector3(3f, 0f, 0f); // Offset from start to end
    public float moveDuration = 2f;
    public Ease easeType = Ease.InOutSine;

    private Vector3 startPoint;
    private Vector3 endPoint;
    private Tween roamingTween;

    void Start()
    {
        if (targetObject == null)
        {
            Debug.LogWarning("No target object assigned to RoamingMover.");
            return;
        }

        startPoint = targetObject.position;
        endPoint = startPoint + offset;

        if (Application.isPlaying)
        {
            Play();
        }
    }

    public void Play()
    {
        if (roamingTween != null && roamingTween.IsPlaying())
            return;

        targetObject.position = startPoint;

        roamingTween = targetObject.DOMove(endPoint, moveDuration)
            .SetEase(easeType)
            .SetLoops(-1, LoopType.Yoyo);
    }

    public void Stop()
    {
        if (roamingTween != null)
        {
            roamingTween.Kill();
            roamingTween = null;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (targetObject == null) return;

        Vector3 startPos = Application.isPlaying ? startPoint : targetObject.position;
        Vector3 endPos = startPos + offset;

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(endPos, 0.2f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(startPos, endPos);
    }
}
