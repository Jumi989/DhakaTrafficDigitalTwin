
using UnityEngine;

public class VehicleMovement : MonoBehaviour
{
    public float speed = 2f;

    void Update()
    {
        // Move the vehicle upward every frame
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }
}
