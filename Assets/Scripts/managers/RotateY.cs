using UnityEngine;

public class RotateY : MonoBehaviour
{
    public float speed = 80f;

    void Update()
    {
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }
}