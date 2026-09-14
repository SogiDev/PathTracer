using UnityEngine;

public class FlashingLight : MonoBehaviour
{
    public enum FlashMode
    {
        Sine,
        Blink
    }

    [SerializeField] private Light targetLight;
    [SerializeField] private FlashMode mode = FlashMode.Sine;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float minIntensity = 0f;
    [SerializeField] private float maxIntensity = 1f;

    private float timer;

    private void Awake()
    {
        if (targetLight == null)
        {
            targetLight = GetComponent<Light>();
        }
    }

    private void Update()
    {
        if (targetLight == null)
        {
            return;
        }

        timer += Time.deltaTime * speed;

        float t = mode == FlashMode.Sine
            ? (Mathf.Sin(timer * Mathf.PI * 2f) + 1f) * 0.5f
            : (Mathf.Repeat(timer, 1f) < 0.5f ? 1f : 0f);

        targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
}
