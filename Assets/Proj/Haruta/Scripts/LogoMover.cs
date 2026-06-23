using UnityEngine;

public class LogoMover : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float moveAmount = 20.0f; // 上下移動量
    [SerializeField] private float moveSpeed = 1.5f;  // 揺れる速さ

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float y = Mathf.Sin(Time.time * moveSpeed) * moveAmount;

        transform.position = startPosition + Vector3.up * y;
    }
}