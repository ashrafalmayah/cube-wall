using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public PlayerController player;
        // The power up prefab
    public GameObject powerUpPrefab;

    // The duration of the power up
    public float duration;

    // The time between power ups spawning
    public float spawnTime;

    // The time the power up has been active for
    private float activeTime;

    // The current power up object
    private GameObject currentPowerUp;

    // The current power up script
    private PowerUps currentPowerUpScript;

    void Start()
    {
        // Start spawning power ups
        
    }

    void Update()
    {
        // If a power up is active
        if (currentPowerUp != null)
        {
            // Increment the active time
            activeTime += Time.deltaTime;

            // If the active time is greater than the duration of the power up
            if (activeTime >= currentPowerUpScript.duration)
            {
                // Deactivate the power up
                DeactivatePowerUp();
            }
        }
    }

    // Function to spawn a power up
    void SpawnPowerUp()
    {
        // Instantiate the power up prefab
        currentPowerUp = Instantiate(powerUpPrefab);

        // Get the PowerUp script of the power up object
        currentPowerUpScript = currentPowerUp.GetComponent<PowerUps>();

        // Set the duration of the power up
        currentPowerUpScript.duration = duration;

        // Set the power up's position to the player's position
        currentPowerUp.transform.position = player.transform.position;
    }

    // Function to deactivate the current power up
    void DeactivatePowerUp()
    {
        // Destroy the current power up object
        Destroy(currentPowerUp);

        // Set the current power up object to null
        currentPowerUp = null;

        // Set the current power up script to null
        currentPowerUpScript = null;

        // Reset the active time
        
    }
}
