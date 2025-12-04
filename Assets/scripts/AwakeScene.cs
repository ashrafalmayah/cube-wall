using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AwakeScene : MonoBehaviour
{
    [SerializeField]private Manager manager;
    private void Awake() {
        manager.LoadLevel();
    }
}
