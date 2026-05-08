using UnityEngine;
using DG.Tweening;

public class BackgroundMover : MonoBehaviour
{
    [SerializeField] private float moveDistance = 20f;
    [SerializeField] private float moveDuration = 1.5f;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;

        GameManager.Instance.OnWaveEnded += MoveForward;
    }

    private void MoveForward()
    {
        Vector3 targetPos = transform.position + Vector3.right * moveDistance;

        transform.DOMove(targetPos, moveDuration)
                 .SetEase(Ease.InOutSine);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}