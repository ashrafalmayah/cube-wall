using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpsGenerator : MonoBehaviour
{
    public GameObject[] PowerUpPrefab; // Prefab of the coin object
    private float minHeight = 0.3f; // Minimum height of the coin line
    private float maxHeight = 1.5f; // Maximum height of the coin line
    private float minWidth = -1.3f;
    private float maxWidth = 1.3f;
    private float minDipth = 0.3f;
    private float maxDipth = 1.3f;

    void Start()
    {
        // Generate a random height for the coin line
        float randomHeight = Random.Range(minHeight, maxHeight);
        float randomWidth = Random.Range(minWidth, maxWidth);
        float randomDipth = Random.Range(minDipth, maxDipth);

            // Generate a random height for the current coin
            //float coinHeight = Random.Range(randomHeight - 0.5f, randomHeight + 0.5f);

            // Create the coin object at the current position
        float chance = Random.Range(0,10);
            if(chance == 0){
            Vector3 PowerUpPosition = new Vector3(randomWidth, randomHeight, transform.position.z + randomDipth);
            Instantiate(PowerUpPrefab[Random.Range(0,PowerUpPrefab.Length)], PowerUpPosition,Quaternion.identity,transform);
            }
    }
}
