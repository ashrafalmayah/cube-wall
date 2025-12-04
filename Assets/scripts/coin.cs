using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coin : MonoBehaviour
{
    private GameObject Player;
    public float MagnetSpeed = 5;
    public bool Magnet = false;
    private void FixedUpdate() {
        //transform.localScale = new Vector3(0.3f,0.3f,0.05f);
        Player = GameObject.FindGameObjectWithTag("Player");
        gameObject.transform.Rotate(new Vector3(0,1f,0));
        if(Magnet && Vector3.Distance(transform.position,Player.transform.position)<5){
            gameObject.transform.position = Vector3.Lerp(transform.position,Player.transform.position,MagnetSpeed*Time.deltaTime);
        }
    }
}
