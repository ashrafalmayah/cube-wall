using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstaclesRemover : MonoBehaviour
{
    private void FixedUpdate(){
        if(transform.parent.position.z<-18){
            transform.position = Vector3.Lerp(transform.position,transform.position + new Vector3(0,-3,0),2*Time.deltaTime);
        }
    }
}
