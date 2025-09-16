using UnityEngine;
using UnityEngine.InputSystem; 

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4f;
    private Vector2 moveInput;

    void Update()
    {

        moveInput = Keyboard.current.wKey.isPressed ? Vector2.up :
                    Keyboard.current.sKey.isPressed ? Vector2.down :
                    Keyboard.current.aKey.isPressed ? Vector2.left :
                    Keyboard.current.dKey.isPressed ? Vector2.right : Vector2.zero;


        Vector3 moveDir = new Vector3(moveInput.x, moveInput.y, 0f);
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }
}
