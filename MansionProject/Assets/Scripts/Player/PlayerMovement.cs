
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class PlayerMovement : MonoBehaviour // modifierad skript av https://www.youtube.com/watch?v=HCaSnZvs90g
{
    [SerializeField] private float playerSpeed;
    [SerializeField] private float rotationSpeed;
    private Vector2 playerInput;
    [SerializeField] private int movementLocks = 0;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }


    private void OnEnable()
    {
        movementLocks = 0;
        Dialogue.OnDialogueStart += DisableMovement;
        Dialogue.OnDialogueEnd += EnableMovement;
        PanelView.OnPanelOpen += DisableMovement;
        PanelView.OnPanelClose += EnableMovement;
    }
    private void OnDestroy()
    {
        Dialogue.OnDialogueStart -= DisableMovement;
        Dialogue.OnDialogueEnd -= EnableMovement;
        PanelView.OnPanelOpen -= DisableMovement;
        PanelView.OnPanelClose -= EnableMovement;
    }
    private void Update()
    {
        playerInput.x = Input.GetAxisRaw("Horizontal");
        playerInput.y = Input.GetAxisRaw("Vertical");

        playerInput.Normalize();
    }
    private void FixedUpdate()
    { 
        if (movementLocks <= 0)
        {
            rb.linearVelocity = playerInput * playerSpeed * Time.deltaTime;
            RotatePlayer();
        }
      
    } 
    private void RotatePlayer()
    {
        Vector2 movementDirecion = new Vector2(playerInput.x, playerInput.y);
        float inputMagnitude = Mathf.Clamp01(movementDirecion.magnitude);
        movementDirecion.Normalize(); 

        if (movementDirecion != Vector2.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(Vector3.forward, movementDirecion);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
        }
    }
    public void DisableMovement()
    {
        movementLocks ++; 
        rb.linearVelocity = Vector2.zero;
    }
    public void EnableMovement() => movementLocks --;

}
