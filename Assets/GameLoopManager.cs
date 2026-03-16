using UnityEngine;
using TMPro; // Required for TextMeshPro UI elements

public class GameLoopManager : MonoBehaviour
{
    [Tooltip("Drag your Text (TMP) object here from the Hierarchy")]
    public GameObject winTextUI;

    // This built-in function is called the moment another collider enters this object's trigger collider
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object that entered the trigger has the "Player" tag
        if (other.CompareTag("Player"))
        {
            Debug.Log("Maze Completed!");

            // Turn on the Victory text
            if (winTextUI != null)
            {
                winTextUI.SetActive(true);
            }

            // Optional: Freeze the ball by turning off its physics so it stops rolling
            Rigidbody playerRb = other.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                playerRb.isKinematic = true;
            }
        }
    }
}