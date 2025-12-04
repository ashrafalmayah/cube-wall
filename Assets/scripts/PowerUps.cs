using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUps : MonoBehaviour
{
    public enum PowerUpType
{
ExtraLife,
Magnet
}
public PowerUpType type;
public int value;
public float duration = 10;

private void OnTriggerEnter(Collider other)
{
    
    if (other.CompareTag("Player"))
    {
        switch (type)
        {
            case PowerUpType.ExtraLife:
                other.GetComponent<PlayerController>().Lives++;
                // Debug.Log("b"+other.GetComponent<PlayerController>().Lives);
                break;
            case PowerUpType.Magnet:
                other.GetComponent<PlayerController>().ActivateMagnet(duration);
                break;
        }

        Destroy(gameObject);
    }
}

}
