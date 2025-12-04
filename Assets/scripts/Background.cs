using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Background : MonoBehaviour
{
    public Manager manager;
    //private Vector3 Pos = ();
    private bool Hidden = false;
    private Vector3 RandomPos;
    private void Awake() {
        manager = GameObject.Find("Manager").GetComponent<Manager>();
    }
    void FixedUpdate()
    {
        if(transform.position.z <-20)Hidden = true;
        
        if(manager.Playing){
            transform.position += new Vector3(0.0f,0.0f,-manager.ObsticlesSpeed * Time.deltaTime);
            if(Hidden){
                RandomPos = new Vector3(Random.Range(-1,1),Random.Range(-3,4),Random.Range(20,30)) + transform.parent.position;
                transform.position = RandomPos;
                Hidden = false;
            }
        }
    }
}
