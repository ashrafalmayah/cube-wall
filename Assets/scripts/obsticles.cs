using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class obsticles : MonoBehaviour
{
    public Manager manager;
    private void Awake() {
        manager = GameObject.Find("Manager").GetComponent<Manager>();
    }
    void FixedUpdate()
    {
        
        if(manager.Playing){
            transform.position += new Vector3(0.0f,0.0f,-manager.ObsticlesSpeed * Time.deltaTime);
        }
    }
}
