using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float rotationSpeed = 10f; // Speed of rotation in degrees per second
    private Transform transform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
