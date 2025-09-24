using UnityEngine;
using UnityEngine.InputSystem;

public class MovementPlayer : MonoBehaviour
{
    private Movement movement;
    private Animator animator;
    private int posX;
    private int posY;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        movement = new Movement();
    }
    private void Start()
    {
        posX = Animator.StringToHash("pos X");
        posY = Animator.StringToHash("pos Y");
    }

    void FixedUpdate()
    {
        Vector2 animaciones = movement.Player.Move.ReadValue<Vector2>() ;
        animator.SetFloat("pos X", animaciones.x,0.1f,Time.fixedDeltaTime);
        animator.SetFloat(posY, animaciones.y, 0.1f, Time.fixedDeltaTime);
    }

    private void OnEnable()
    {
        movement.Enable();
    }
    private void OnDisable()
    {
        movement.Disable();
    }
    
}
