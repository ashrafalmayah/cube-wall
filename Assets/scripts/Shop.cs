using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shop : MonoBehaviour
{
    private float rotate = 1;
    void Start()
    {
        gameObject.layer = LayerMask.NameToLayer("UI");
    }

    void FixedUpdate()
    {
        transform.Rotate(new Vector3 (0,rotate,0));
    }
}
