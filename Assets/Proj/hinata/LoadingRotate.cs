using UnityEngine;
using UnityEngine.UI;

public class LoadingRotate : MonoBehaviour
{
    [SerializeField] private Image[] images;

    [SerializeField] private float interval = 0.1f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            RotateSprites();
        }
    }

    private void RotateSprites()
    {
        Sprite lastSprite = images[images.Length - 1].sprite;

        for (int i = images.Length - 1; i > 0; i--)
        {
            images[i].sprite = images[i - 1].sprite;
        }

        images[0].sprite = lastSprite;
    }
}