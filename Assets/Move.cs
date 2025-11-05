using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator anim;
    private Vector2 moveInput;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }


    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        bool isMoving = moveInput.sqrMagnitude !> 0;
        anim.SetBool("isMoving", isMoving);
    }
}
