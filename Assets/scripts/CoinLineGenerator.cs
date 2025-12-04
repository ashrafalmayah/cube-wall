using UnityEngine;

public class CoinLineGenerator : MonoBehaviour
{
    public GameObject coinPrefab; // Prefab of the coin object
    private float lineLength = 5f; // Length of the line of coins
    private float minHeight = 0.3f; // Minimum height of the coin line
    private float maxHeight = 1.5f; // Maximum height of the coin line
    private float minWidth = -1.3f;
    private float maxWidth = 1.3f;

    void Start()
    {
        // Generate a random height for the coin line
        float randomHeight = Random.Range(minHeight, maxHeight);
        float randomWidth = Random.Range(minWidth, maxWidth);
        lineLength = Random.Range(1,6);

        // Generate the coin line
        for (float x = 0; x < lineLength; x += 0.5f)
        {
            // Generate a random height for the current coin
            //float coinHeight = Random.Range(randomHeight - 0.5f, randomHeight + 0.5f);

            // Create the coin object at the current position
            Vector3 coinPosition = new Vector3(randomWidth, randomHeight, transform.position.z + x);
            Instantiate(coinPrefab, coinPosition,Quaternion.identity,transform);
        }
    }
}
