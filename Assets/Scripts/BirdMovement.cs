using UnityEngine;
using UnityEngine.InputSystem;

public class BirdMovement : MonoBehaviour
{
    public Rigidbody2D RB;
    private InputAction FlapAction;
    void Start()
    {
        FlapAction = InputSystem.actions.FindAction("Flap");

        FlapAction.performed += Flap;
    }
    void Update()
    {

    }
    private void Flap(InputAction.CallbackContext context)
    {
        Debug.Log("hello");
        RB.linearVelocity =  Vector2.up * 5f;
    }
}
