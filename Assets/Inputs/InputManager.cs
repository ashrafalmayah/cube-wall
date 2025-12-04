using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private TouchControls touchControls;
    public Vector2 touch;
    public Vector2 mouse;
    [SerializeField]private GameObject player;
    private void Awake() {
        touchControls = new TouchControls();
    }
    private void OnEnable() {
        touchControls.Enable();
    }
    private void OnDisable() {
        touchControls.Disable();
    }
    private void Start() {
        touchControls.Touch.Move.performed += MoveTouch;
        touchControls.Mouse.Move.performed += MoveMouse;
    }
    private void MoveTouch(InputAction.CallbackContext context){
        touch = touchControls.Touch.Move.ReadValue<Vector2>();
    }
    private void MoveMouse(InputAction.CallbackContext context){
        mouse = touchControls.Mouse.Move.ReadValue<Vector2>();
    }
}
