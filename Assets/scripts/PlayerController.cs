using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    private float Speed = 5;
    public string SkinName;
    public int SkinPrice = 1000;
    public float movementVertical;
    public float movementHorizontal;
    private Vector3 movementSpeedIfApplied;
    public InputManager inputManager;
    private Vector3 touch;
    private Vector3 mouse;
    private Manager manager;
    public float Money;
    GameObject[] Coins;
    private float ComboInterval = 1;
    private float Combo = 1;
    private float ComboTimer = 0;
    public float Lives = 0;
    public float duration;
    public bool Magnet = false;
    public bool ActivePowerUp;
    void Start()
    {
        Lives = 0;
        manager = GameObject.Find("Manager").GetComponent<Manager>();
        inputManager = GetComponent<InputManager>();
    }

    void Update()
    {
        ComboTimer += Time.deltaTime;
        if(ComboTimer>ComboInterval) Combo=0;
        if(manager.Playing)
        if(manager.controlType == Manager.ControlType.touch)
        calculateMovementTouch();
        else if(manager.controlType == Manager.ControlType.keyboard)
        calculateMovementKeyboard();
        else if(manager.controlType == Manager.ControlType.mouse)
        calculateMovementKeyboard();
        ManagePowerUps();
    }

    void calculateMovementKeyboard(){
        movementVertical = Input.GetAxis("Vertical") * 2.0f * Speed * Time.deltaTime;
        movementHorizontal = Input.GetAxis("Horizontal") * 2.0f * Speed * Time.deltaTime;
        movementSpeedIfApplied = transform.position + new Vector3(movementHorizontal,movementVertical,0.0f);
        if(movementSpeedIfApplied.y > 1.75f){transform.position =  new Vector3(transform.position.x,1.75f,transform.position.z);}
        else if(movementSpeedIfApplied.y < 0.25f){transform.position =  new Vector3(transform.position.x,0.25f,transform.position.z);}
        else{transform.position += new Vector3(0.0f,movementVertical,0.0f);}
        if(movementSpeedIfApplied.x > 1.25f){transform.position =  new Vector3(1.25f,transform.position.y,transform.position.z);}
        else if(movementSpeedIfApplied.x < -1.25f){transform.position =  new Vector3(-1.25f,transform.position.y,transform.position.z);}
        else{transform.position += new Vector3(movementHorizontal,0.0f,0.0f);}
    }

    void calculateMovementTouch(){
        touch = inputManager.touch;
        movementVertical = touch.y * Time.deltaTime * 0.03f * Speed;
        movementHorizontal = touch.x * Time.deltaTime * 0.03f * Speed;
        movementSpeedIfApplied = transform.position + new Vector3(movementHorizontal,movementVertical,0.0f);
        if(movementSpeedIfApplied.y > 1.75f){transform.position =  new Vector3(transform.position.x,1.75f,transform.position.z);}
        else if(movementSpeedIfApplied.y < 0.25f){transform.position =  new Vector3(transform.position.x,0.25f,transform.position.z);}
        else{transform.position += new Vector3(0.0f,movementVertical,0.0f);}
        if(movementSpeedIfApplied.x > 1.25f){transform.position =  new Vector3(1.25f,transform.position.y,transform.position.z);}
        else if(movementSpeedIfApplied.x < -1.25f){transform.position =  new Vector3(-1.25f,transform.position.y,transform.position.z);}
        else{transform.position += new Vector3(movementHorizontal,0.0f,0.0f);}
    }

    void calculateMovementMouse(){
        mouse = inputManager.mouse;
        movementVertical = mouse.y * Time.deltaTime * 0.03f * Speed;
        movementHorizontal = mouse.x * Time.deltaTime * 0.03f * Speed;
        movementSpeedIfApplied = transform.position + new Vector3(movementHorizontal,movementVertical,0.0f);
        if(movementSpeedIfApplied.y > 1.75f){transform.position =  new Vector3(transform.position.x,1.75f,transform.position.z);}
        else if(movementSpeedIfApplied.y < 0.25f){transform.position =  new Vector3(transform.position.x,0.25f,transform.position.z);}
        else{transform.position += new Vector3(0.0f,movementVertical,0.0f);}
        if(movementSpeedIfApplied.x > 1.25f){transform.position =  new Vector3(1.25f,transform.position.y,transform.position.z);}
        else if(movementSpeedIfApplied.x < -1.25f){transform.position =  new Vector3(-1.25f,transform.position.y,transform.position.z);}
        else{transform.position += new Vector3(movementHorizontal,0.0f,0.0f);}
    }
    private void ManagePowerUps(){
        if (ActivePowerUp)
        {
            // Increment the active time
            duration -= Time.deltaTime;

            // If the active time is greater than the duration of the power up
            if (duration <= 0)
            {
                // Deactivate the power up
                DeactivatePowerUp();
            }
        }
        if(Magnet){
            GameObject[] Coins = GameObject.FindGameObjectsWithTag("Coins");
        for (int i = 0; i < Coins.Length; i++)
        {
            Coins[i].GetComponent<coin>().Magnet = true;
        }
        }
    }
    public void ActivateMagnet(float Duration){
        duration = Duration;
        Magnet = true;
        ActivePowerUp = true;
    }

    public void DeactivatePowerUp(){
        Magnet = false;
        GameObject[] Coins = GameObject.FindGameObjectsWithTag("Coins");
        for (int i = 0; i < Coins.Length; i++)
        {
            Coins[i].GetComponent<coin>().Magnet = false;
        }
    }

    public float GetCombo(){
        return Combo;
    }

    private void OnCollisionEnter(Collision collision) {Debug.Log("hit");
        if(collision.collider.CompareTag("Obsticle")){
        
            if(Lives == 0)
                manager.GameOver();
            else {Lives--; Destroy(collision.gameObject);}}
    }
    int temp=0;
    private void OnTriggerEnter(Collider collider) {
        if(collider.CompareTag("Coins")){
            manager.PlayCoinSound();
            Money++;
            temp++;
            if(temp>4){
            Combo*=2;
            temp = 0;}
            ComboTimer = 0;
            Destroy(collider.gameObject);
        }
        if(collider.CompareTag("FinishLine")){
            manager.Win();
        }
    }
}
