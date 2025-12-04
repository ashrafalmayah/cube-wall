using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChooseLevel : MonoBehaviour
{
    public Manager manager;
    private Button button;
    private void Start() {
        manager = GameObject.Find("Manager").GetComponent<Manager>();
        button = gameObject.GetComponent<Button>();
        button.onClick.AddListener(manager.ChooseLevel);
    }
}
