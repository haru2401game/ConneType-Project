using UnityEngine;

public class BlinkUI : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float blinkSpeed = 2.0f;
    [SerializeField] private float minAlpha = 0.2f;
    [SerializeField] private float maxAlpha = 1.0f;

    private CanvasGroup canvasGroup;

    private void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        float alpha = Mathf.Lerp(
            minAlpha,
            maxAlpha,
            (Mathf.Sin(Time.time * blinkSpeed) + 1.0f) * 0.5f);

        canvasGroup.alpha = alpha;
    }
}