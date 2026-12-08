using Unity.Cinemachine;
using UnityEngine;

public class BobAndRotate : MonoBehaviour
{
    [SerializeField] float yOffset = 0;

    [SerializeField, Range(0,2)] float bobbingSpeed = 1f;

    [SerializeField, Range(0,2)] float upDownDifference = 1;

    [SerializeField, Range(-1000,1000)] float xRotationSpeed = 0;

    [SerializeField, Range(-1000, 1000)] float yRotationSpeed = 0;

    [SerializeField, Range(-1000, 1000)] float zRotationSpeed = 0;

    Vector3 originalPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position += new Vector3(0, yOffset, 0);

        originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        //Bobbing
        transform.position = originalPosition + Mathf.Sin(Time.time * bobbingSpeed) * (upDownDifference / 2) * Vector3.up;

        //Rotating
        transform.Rotate(new Vector3(xRotationSpeed, yRotationSpeed, zRotationSpeed) * Time.deltaTime);
    }
}
