using UnityEngine;

public class SwordRotator : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 90f;
    public Vector3 rotationAxis = Vector3.up;

    [Header("Floating")]
    public float floatAmplitude = 0.05f;
    public float floatFrequency = 1f;

    private Vector3 originPosition;

    private void Start()
    {
        originPosition = transform.localPosition;
    }

    private void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime, Space.World);

        float offsetY = Mathf.Sin(Time.time * floatFrequency * Mathf.PI * 2f) * floatAmplitude;
        transform.localPosition = originPosition + new Vector3(0f, offsetY, 0f);
    }
}
