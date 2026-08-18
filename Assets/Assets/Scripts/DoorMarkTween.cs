using UnityEngine;
using DG.Tweening;

public class DoorMark : MonoBehaviour
{
    [Header("Floating Effect (Up / Down)")]
    [SerializeField] private bool useFloating = true;
    [SerializeField] private float floatDistance = 0.3f;
    [SerializeField] private float floatDuration = 1f;

    [Header("Scaling Effect (Pulse)")]
    [SerializeField] private bool usePulse = true;
    [SerializeField] private float scaleMultiplier = 1.2f;
    [SerializeField] private float pulseDuration = 0.8f;

    [Header("Transparency Effect (Flicker / Fade)")]
    [SerializeField] private bool useFlicker = false;
    [SerializeField] private float minAlpha = 0.3f;
    [SerializeField] private float flickerDuration = 0.6f;

    private SpriteRenderer spriteRenderer;
    private Vector3 initialScale;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        initialScale = transform.localScale;
    }

    private void Start()
    {
        StartAnimations();
    }

    private void StartAnimations()
    {
        if (useFloating)
        {
            transform.DOLocalMoveY(transform.localPosition.y + floatDistance, floatDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        if (usePulse)
        {
            transform.DOScale(initialScale * scaleMultiplier, pulseDuration)
                .SetEase(Ease.InOutQuad)
                .SetLoops(-1, LoopType.Yoyo);
        }

        if (useFlicker && spriteRenderer != null)
        {
            spriteRenderer.DOFade(minAlpha, flickerDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }
    }

    private void KillTweens()
    {
        transform.DOKill();
        if (spriteRenderer != null)
        {
            spriteRenderer.DOKill();
        }
    }

    private void OnDestroy()
    {
        KillTweens();
    }
}