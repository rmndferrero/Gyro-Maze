using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GyroController : MonoBehaviour
{
    [Tooltip("Adjust this to make the ball move faster or slower.")]
    public float speed = 100f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Check if the device has a gyroscope and enable it
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
        else
        {
            Debug.LogWarning("Gyroscope is not supported on this device!");
        }
    }

    // We use FixedUpdate for physics calculations
    void FixedUpdate()
    {
        if (SystemInfo.supportsGyroscope)
        {
            // Get the gravity vector from the device's gyroscope
            // When the phone is flat on a table, gravity is pushing straight down on the Z axis (0, 0, -1)
            // Tilting the phone shifts that gravity value into the X and Y axes.
            Vector3 deviceGravity = Input.gyro.gravity;

            // Map the phone's X and Y tilt to the game world's X and Z axes
            Vector3 movement = new Vector3(deviceGravity.x, 0.0f, deviceGravity.y);

            // Apply the force to the ball
            rb.AddForce(movement * speed);
        }
    }
}