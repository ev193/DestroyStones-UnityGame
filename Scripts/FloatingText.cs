using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float moveUpSpeed = 50f;
    public float duration = 1.0f;
    private float timer = 0f;

    public void SetText(string value, Color color)
    {
        text.text = value;
        text.color = color;
    }

    void Update()
    {
        timer += Time.deltaTime;
        transform.position += Vector3.up * moveUpSpeed * Time.deltaTime;

        // Fade out
        Color c = text.color;
        c.a = Mathf.Lerp(1f, 0f, timer / duration);
        text.color = c;

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
